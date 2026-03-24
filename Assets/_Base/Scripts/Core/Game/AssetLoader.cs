using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;

namespace Base
{
    public class AssetLoader : MonoBehaviour
    {
        private readonly Dictionary<string, object> _cache = new();

        private void OnDestroy()
        {
            ReleaseAll();
        }

        public async UniTask<T> LoadAsync<T>(string key) where T : Object
        {
            // Note: Trả về từ cache nếu đã load
            if (_cache.TryGetValue(key, out var cached))
                return cached as T;

            // Note: Load từ Addressables
            AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(key);
            await handle.Task;

            if (handle.Status != AsyncOperationStatus.Succeeded)
                throw new Exception($"Failed to load asset: {key}");

            T asset = handle.Result;
            _cache[key] = asset;
            return asset;
        }

        public async UniTask<T> LoadPrefab<T>() where T : Object
        {
            string key = typeof(T).Name;
            var async = await LoadAsync<GameObject>(key);
            return async.GetComponent<T>();
        }

        public void Release(string key)
        {
            if (_cache.TryGetValue(key, out var obj))
            {
                Addressables.Release(obj);
                _cache.Remove(key);
            }
        }

        private void ReleaseAll()
        {
            foreach (var obj in _cache.Values)
            {
                Addressables.Release(obj);
            }

            _cache.Clear();
        }
    }
}