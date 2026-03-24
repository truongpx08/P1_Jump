using UnityEngine;

namespace Base
{
    public static class CameraHelper
    {
        // Note: Lấy 4 viền camera 2D (Orthographic)
        public static CameraBounds GetCameraBounds(Camera cam)
        {
            if (cam == null)
                return new CameraBounds();

            // Note: Tính kích thước camera
            float camHeight = cam.orthographicSize;
            float camWidth = camHeight * cam.aspect;
            Vector3 camPos = cam.transform.position;

            return new CameraBounds
            {
                left = camPos.x - camWidth,
                right = camPos.x + camWidth,
                bottom = camPos.y - camHeight,
                top = camPos.y + camHeight
            };
        }

        // Note: Lấy từng cạnh riêng lẻ (nhanh hơn nếu chỉ cần 1 cạnh)
        public static float GetCameraLeft(Camera cam)
        {
            if (cam == null) return 0f;
            float camWidth = cam.orthographicSize * cam.aspect;
            return cam.transform.position.x - camWidth;
        }

        public static float GetCameraRight(Camera cam)
        {
            if (cam == null) return 0f;
            float camWidth = cam.orthographicSize * cam.aspect;
            return cam.transform.position.x + camWidth;
        }

        public static float GetCameraBottom(Camera cam)
        {
            if (cam == null) return 0f;
            return cam.transform.position.y - cam.orthographicSize;
        }

        public static float GetCameraTop(Camera cam)
        {
            if (cam == null) return 0f;
            return cam.transform.position.y + cam.orthographicSize;
        }

        // Note: Kiểm tra 1 điểm có nằm trong camera không
        public static bool IsPointInside(Vector3 point, Camera cam)
        {
            var bounds = GetCameraBounds(cam);
            return point.x >= bounds.left && point.x <= bounds.right &&
                   point.y >= bounds.bottom && point.y <= bounds.top;
        }

        public static bool IsPointInside(Vector3 point, CameraBounds bounds)
        {
            return point.x >= bounds.left && point.x <= bounds.right &&
                   point.y >= bounds.bottom && point.y <= bounds.top;
        }

        // Note: Chỉ check viền TOP (tối ưu cho lift up) ✅
        public static bool IsPointBelowCameraTop(Vector3 point, Camera cam)
        {
            if (cam == null) return true;
            return point.y <= GetCameraTop(cam);
        }

        // Note: Chỉ check viền BOTTOM
        public static bool IsPointAboveCameraBottom(Vector3 point, Camera cam)
        {
            if (cam == null) return true;
            return point.y >= GetCameraBottom(cam);
        }

        // Note: Kiểm tra object (có SpriteRenderer) có nằm HOÀN TOÀN trong camera không
        public static bool IsObjectFullyInside(SpriteRenderer sprite, Camera cam)
        {
            if (sprite == null) return false;

            var bounds = GetCameraBounds(cam);
            var spriteBounds = sprite.bounds;

            // Note: Lấy 4 cạnh của sprite
            float objLeft = spriteBounds.min.x;
            float objRight = spriteBounds.max.x;
            float objBottom = spriteBounds.min.y;
            float objTop = spriteBounds.max.y;

            // Note: Kiểm tra tất cả 4 cạnh có nằm trong camera không
            return objLeft >= bounds.left && objRight <= bounds.right &&
                   objBottom >= bounds.bottom && objTop <= bounds.top;
        }

        // Note: Kiểm tra object có GIAO với camera không (một phần trong camera)
        public static bool IsObjectPartiallyInside(SpriteRenderer sprite, Camera cam)
        {
            if (sprite == null) return false;

            var bounds = GetCameraBounds(cam);
            var spriteBounds = sprite.bounds;

            float objLeft = spriteBounds.min.x;
            float objRight = spriteBounds.max.x;
            float objBottom = spriteBounds.min.y;
            float objTop = spriteBounds.max.y;

            // Note: Kiểm tra có overlap không
            return !(objRight < bounds.left || objLeft > bounds.right ||
                     objTop < bounds.bottom || objBottom > bounds.top);
        }

        // Note: Clamp một điểm vào trong camera bounds
        public static Vector3 ClampPointToCamera(Vector3 point, Camera cam)
        {
            var bounds = GetCameraBounds(cam);

            point.x = UnityEngine.Mathf.Clamp(point.x, bounds.left, bounds.right);
            point.y = UnityEngine.Mathf.Clamp(point.y, bounds.bottom, bounds.top);

            return point;
        }

        // Note: Clamp một điểm vào trong camera bounds với margin
        public static Vector3 ClampPointToCameraWithMargin(Vector3 point, Camera cam, float margin)
        {
            var bounds = GetCameraBounds(cam);

            point.x = UnityEngine.Mathf.Clamp(point.x, bounds.left + margin, bounds.right - margin);
            point.y = UnityEngine.Mathf.Clamp(point.y, bounds.bottom + margin, bounds.top - margin);

            return point;
        }

        // Note: Clamp object (sprite) để nằm HOÀN TOÀN trong camera
        public static Vector3 ClampObjectToCamera(Vector3 position, SpriteRenderer sprite, Camera cam)
        {
            if (sprite == null || cam == null) return position;

            var bounds = GetCameraBounds(cam);
            var spriteBounds = sprite.bounds;

            // Note: Tính margin dựa trên kích thước sprite
            float halfWidth = spriteBounds.extents.x;
            float halfHeight = spriteBounds.extents.y;

            position.x = UnityEngine.Mathf.Clamp(position.x, bounds.left + halfWidth, bounds.right - halfWidth);
            position.y = UnityEngine.Mathf.Clamp(position.y, bounds.bottom + halfHeight, bounds.top - halfHeight);

            return position;
        }

        // Note: Tính khoảng cách từ điểm đến viền camera gần nhất
        public static float DistanceToNearestEdge(Vector3 point, Camera cam)
        {
            var bounds = GetCameraBounds(cam);

            float distLeft = point.x - bounds.left;
            float distRight = bounds.right - point.x;
            float distBottom = point.y - bounds.bottom;
            float distTop = bounds.top - point.y;

            return UnityEngine.Mathf.Min(distLeft, distRight, distBottom, distTop);
        }

        // Note: Kiểm tra điểm có gần viền camera không
        public static bool IsNearEdge(Vector3 point, Camera cam, float threshold)
        {
            return DistanceToNearestEdge(point, cam) < threshold;
        }
    }

    // Note: Struct đơn giản lưu 4 viền
    public struct CameraBounds
    {
        public float left;
        public float right;
        public float bottom;
        public float top;

        public override string ToString()
        {
            return $"CameraBounds(L:{left:F2}, R:{right:F2}, B:{bottom:F2}, T:{top:F2})";
        }

        // Note: Tính width và height
        public float Width => right - left;
        public float Height => top - bottom;
        public Vector2 Size => new Vector2(Width, Height);
        public Vector2 Center => new Vector2((left + right) / 2f, (bottom + top) / 2f);
    }
}