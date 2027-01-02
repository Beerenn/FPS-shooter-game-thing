using UnityEngine;
using UnityEngine.InputSystem;

public class Utils : MonoBehaviour
{
    public static TextMesh CreateWorldText(Transform parent, string text, Vector3 localPos, int fontSize, Color color, TextAnchor textAnchor)
    {
        GameObject gameObject = new GameObject("World_Text", typeof(TextMesh));
        Transform transform = gameObject.transform;
        transform.SetParent(parent);
        transform.localPosition = localPos;

        transform.localScale *= 0.1f;

        TextMesh textMesh = gameObject.GetComponent<TextMesh>();
        textMesh.text = text;
        textMesh.fontSize = fontSize;
        textMesh.color = color;
        textMesh.anchor = textAnchor;

        return textMesh;
    }

    public static Vector3 GetMouseWorldPosition()
    {
        Vector3 vec = GetMouseWorldPositionWithZ(Mouse.current.position.ReadValue(), Camera.main, out RaycastHit hit);
        vec.z = 0f;
        return vec;
    }
    public static Vector3 GetMouseWorldPosition(out RaycastHit hit)
    {
        Vector3 vec = GetMouseWorldPositionWithZ(Mouse.current.position.ReadValue(), Camera.main, out hit);
        vec.z = 0f;
        return vec;
    }

    public static Vector3 GetMouseWorldPositionWithZ()
    {
        return GetMouseWorldPositionWithZ(Mouse.current.position.ReadValue(), Camera.main, out RaycastHit hit);
    }
    public static Vector3 GetMouseWorldPositionWithZ(Camera worldCamera)
    {
        return GetMouseWorldPositionWithZ(Mouse.current.position.ReadValue(), worldCamera, out RaycastHit hit);
    }
    public static Vector3 GetMouseWorldPositionWithZ(Vector2 screenPos, Camera cam, out RaycastHit hit)
    {
        Ray ray = cam.ScreenPointToRay(screenPos);
        

        if (!Physics.Raycast(ray, out hit))
        {
            return Vector3.positiveInfinity;
        }
        return hit.point;
    }

    public static bool RaycastWithDebug(Ray ray, out RaycastHit hit, Color? color = null, float duration = 0.5f)
    {
        bool didHit = Physics.Raycast(ray, out hit);
        if (didHit)
        {
            Debug.DrawLine(ray.origin, hit.point, color ?? Color.red, duration);
        }
        else
        {
            Debug.DrawRay(ray.origin, ray.direction, color ?? Color.red, duration);
        }

        return didHit;
    }
    public static bool RaycastWithDebug(Vector3 origin, Vector3 direction, out RaycastHit hit, float maxDistance, LayerMask? layerMask = null, QueryTriggerInteraction? queryTriggerInteraction = null, Color? color = null, float duration = 0.5f)
    {
        bool didHit = Physics.Raycast(origin, direction, out hit, maxDistance, layerMask ?? Physics.DefaultRaycastLayers, queryTriggerInteraction ?? QueryTriggerInteraction.UseGlobal);
        if (didHit)
        {
            Debug.DrawLine(origin, hit.point, color ?? Color.red, duration);
        }
        else
        {
            Vector3 RayEndPoint = origin + (direction * maxDistance);
            Debug.DrawLine(origin, RayEndPoint, color ?? Color.red, duration);
        }

        return didHit;
    }
}
