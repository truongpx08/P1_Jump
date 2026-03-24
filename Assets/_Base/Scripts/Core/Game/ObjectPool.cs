using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Base
{
    /// <summary>
    /// Object Pool - Tái sử dụng GameObject để tăng performance
    /// 
    /// Cách dùng:
    ///   GameObject enemy = pool.Spawn(enemyPrefab);
    ///   pool.Despawn(enemy);
    ///   
    /// Hoặc với Component:
    ///   Enemy enemy = pool.Spawn(enemyPrefab);
    ///   pool.Despawn(enemy);
    /// </summary>
    public class ObjectPool : MonoBehaviour
    {
        // ═══════════════════════════════════════════════════════════════
        // CONSTANTS - Giới hạn để tránh memory leak
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Số lượng pool tối đa (mỗi prefab = 1 pool)
        /// VD: 100 prefab khác nhau = 100 pools
        /// </summary>
        private const int MAX_POOLS = 100;

        /// <summary>
        /// Số object tối đa trong 1 pool
        /// VD: Pool "Enemy" chứa tối đa 50 enemy đã tắt
        /// </summary>
        private const int MAX_POOL_SIZE = 50;

        // ═══════════════════════════════════════════════════════════════
        // DICTIONARIES - Lưu trữ pools và tracking
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Lưu trữ pools: PrefabID -> Danh sách object đã tắt
        /// 
        /// VD: 
        ///   12345 (enemyPrefab ID) -> [enemy1, enemy2, enemy3]
        ///   67890 (bulletPrefab ID) -> [bullet1, bullet2]
        /// </summary>
        private readonly Dictionary<int, Queue<GameObject>> pools = new();

        /// <summary>
        /// Track object thuộc prefab nào: ObjectID -> PrefabID
        /// 
        /// Mục đích: Khi Despawn, biết object này bỏ vào pool nào
        /// VD:
        ///   111 (enemy1 ID) -> 12345 (enemyPrefab ID)
        ///   222 (enemy2 ID) -> 12345 (enemyPrefab ID)
        /// </summary>
        private readonly Dictionary<int, int> objectToPrefabMap = new();

        /// <summary>
        /// Track tên -> PrefabID để xử lý Instantiate thủ công
        /// 
        /// Mục đích: Khi user Instantiate rồi Despawn, vẫn vào đúng pool
        /// VD:
        ///   "Enemy" -> 12345 (enemyPrefab ID)
        ///   "Bullet" -> 67890 (bulletPrefab ID)
        /// </summary>
        private readonly Dictionary<string, int> nameToPoolMap = new();

        // ═══════════════════════════════════════════════════════════════
        // SPAWN - Lấy object từ pool (hoặc tạo mới)
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Spawn object (hỗ trợ cả GameObject và Component)
        /// 
        /// Ví dụ:
        ///   GameObject enemy = pool.Spawn(enemyPrefab);
        ///   Enemy enemy = pool.Spawn(enemyPrefab); // enemyPrefab là Enemy component
        /// </summary>
        public T Spawn<T>(T obj, Transform parent = null, float despawnAfter = 0) where T : Component
        {
            if (obj == null)
            {
                Debug.LogError("❌ Prefab is null!");
                return null;
            }

            // Spawn GameObject
            GameObject spawnedGo = Spawn(obj.gameObject, parent, despawnAfter);

            // Return component tương ứng
            return spawnedGo != null ? spawnedGo.GetComponent<T>() : null;
        }

        /// <summary>
        /// Spawn GameObject (logic chính)
        /// 
        /// Flow:
        ///   1. Kiểm tra pool có object không?
        ///      - Có: Lấy ra, bật lên
        ///      - Không: Instantiate mới
        ///   2. Track object
        ///   3. Return
        /// </summary>
        public GameObject Spawn(GameObject prefab, Transform parent = null, float despawnAfter = 0)
        {
            // ─────────────────────────────────────────────────────────
            // BƯỚC 1: Validate
            // ─────────────────────────────────────────────────────────
            if (prefab == null)
            {
                Debug.LogError("❌ Prefab is null!");
                return null;
            }

            // Lấy ID của prefab làm key
            // VD: enemyPrefab.GetInstanceID() = 12345
            int prefabKey = prefab.GetInstanceID();
            GameObject obj;

            // ─────────────────────────────────────────────────────────
            // BƯỚC 2: Lấy từ pool hoặc tạo mới
            // ─────────────────────────────────────────────────────────

            // Kiểm tra pool có object không?
            if (pools.ContainsKey(prefabKey) && pools[prefabKey].Count > 0)
            {
                // ✅ Có trong pool -> Lấy ra
                obj = pools[prefabKey].Dequeue();

                // FIX: Kiểm tra object có bị Destroy thủ công không?
                if (obj == null)
                {
                    Debug.LogWarning("⚠️ Object trong pool bị destroy, tạo mới...");
                    return Spawn(prefab, parent); // Gọi lại để tạo mới
                }

                // Đổi parent
                obj.transform.SetParent(parent);
            }
            else
            {
                // ❌ Không có trong pool -> Tạo mới
                obj = Instantiate(prefab, parent);

                // Tạo pool nếu chưa có
                if (!pools.ContainsKey(prefabKey))
                    pools[prefabKey] = new Queue<GameObject>();
            }

            // Bật object lên
            obj.SetActive(true);

            // ─────────────────────────────────────────────────────────
            // BƯỚC 3: Track object để Despawn sau này
            // ─────────────────────────────────────────────────────────

            // Lưu: object này thuộc prefab nào
            // VD: enemy1 (ID=111) -> enemyPrefab (ID=12345)
            objectToPrefabMap[obj.GetInstanceID()] = prefabKey;

            // Lấy tên (bỏ "(Clone)" do Unity tự thêm)
            // VD: "Enemy(Clone)" -> "Enemy"
            string cleanName = obj.name.Replace("(Clone)", "").Trim();

            // Lưu tên -> prefabKey (để xử lý Instantiate thủ công)
            // FIX: Kiểm tra duplicate name
            if (!nameToPoolMap.ContainsKey(cleanName))
            {
                nameToPoolMap[cleanName] = prefabKey;
            }

            if (despawnAfter > 0)
            {
                DOVirtual.DelayedCall(despawnAfter, () => Despawn(obj));
            }

            return obj;
        }

        // ═══════════════════════════════════════════════════════════════
        // DESPAWN - Trả object về pool
        // ═══════════════════════════════════════════════════════════════


        /// <summary>
        /// Despawn Component (trả về pool)
        /// </summary>
        public void Despawn<T>(T component) where T : Component
        {
            if (component != null)
            {
                Despawn(component.gameObject);
            }
        }

        /// <summary>
        /// Despawn GameObject (logic chính)
        /// 
        /// Flow:
        ///   1. Tìm object này thuộc pool nào
        ///   2. Tắt object
        ///   3. Bỏ vào pool
        /// </summary>
        public void Despawn(GameObject obj)
        {
            // ─────────────────────────────────────────────────────────
            // BƯỚC 1: Validate
            // ─────────────────────────────────────────────────────────
            if (obj == null) return;

            int objectKey = obj.GetInstanceID();
            int prefabKey;

            // ─────────────────────────────────────────────────────────
            // BƯỚC 2: Tìm object này thuộc pool nào
            // ─────────────────────────────────────────────────────────

            // Case 1: Object được Spawn bởi pool -> Có trong map
            if (!objectToPrefabMap.TryGetValue(objectKey, out prefabKey))
            {
                // Case 2: Object được Instantiate thủ công -> Tìm theo tên
                string cleanName = obj.name.Replace("(Clone)", "").Trim();

                if (nameToPoolMap.TryGetValue(cleanName, out prefabKey))
                {
                    // Tìm thấy -> Track object này
                    objectToPrefabMap[objectKey] = prefabKey;
                }
                else
                {
                    // Case 3: Lần đầu gặp object này -> Tạo pool mới

                    // FIX: Giới hạn số pool (tránh tạo vô hạn)
                    if (pools.Count >= MAX_POOLS)
                    {
                        Debug.LogWarning($"⚠️ Đã đạt giới hạn {MAX_POOLS} pools, destroy object");
                        Destroy(obj);
                        return;
                    }

                    // Dùng objectKey làm prefabKey (không có prefab gốc)
                    prefabKey = objectKey;
                    objectToPrefabMap[objectKey] = prefabKey;

                    // FIX: Kiểm tra duplicate name
                    if (!nameToPoolMap.ContainsKey(cleanName))
                    {
                        nameToPoolMap[cleanName] = prefabKey;
                    }

                    Debug.Log($"✅ Tạo pool mới cho: {obj.name}");
                }
            }

            // ─────────────────────────────────────────────────────────
            // BƯỚC 3: Dọn dẹp object
            // ─────────────────────────────────────────────────────────

            obj.transform.DOKill(); // Dừng tất cả DOTween animation
            obj.SetActive(false); // Tắt object
            obj.transform.SetParent(transform); // Chuyển về con của ObjectPool

            // ─────────────────────────────────────────────────────────
            // BƯỚC 4: Bỏ vào pool
            // ─────────────────────────────────────────────────────────

            // Tạo pool nếu chưa có
            if (!pools.ContainsKey(prefabKey))
                pools[prefabKey] = new Queue<GameObject>();

            // FIX: Giới hạn pool size (tránh memory leak)
            if (pools[prefabKey].Count >= MAX_POOL_SIZE)
            {
                Debug.LogWarning($"⚠️ Pool đầy ({MAX_POOL_SIZE}), destroy object");
                Destroy(obj);
                return;
            }

            // Thêm vào cuối hàng đợi
            pools[prefabKey].Enqueue(obj);
        }

        // ═══════════════════════════════════════════════════════════════
        // CLEANUP - Dọn dẹp khi destroy
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Xóa tất cả pools và destroy objects
        /// </summary>
        private void ClearAllPools()
        {
            // Duyệt qua tất cả pools
            foreach (var pool in pools.Values)
            {
                // Destroy tất cả object trong pool
                while (pool.Count > 0)
                {
                    var obj = pool.Dequeue();
                    if (obj != null) Destroy(obj);
                }
            }

            // Clear dictionaries
            pools.Clear();
            objectToPrefabMap.Clear();
            nameToPoolMap.Clear();
        }

        /// <summary>
        /// Gọi khi ObjectPool bị destroy (chuyển scene, tắt game)
        /// </summary>
        private void OnDestroy()
        {
            ClearAllPools();
        }
    }
}