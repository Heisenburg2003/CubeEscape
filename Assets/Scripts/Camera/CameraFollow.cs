using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 offset;
    public static CameraFollow Instance;
    private float shakeTime;
    private float shakeMagnitude;

    private void Awake()
    {
        Instance = this;
    }

    public void Shake(float duration,float magnitude)
    {
        shakeTime = duration;
        shakeMagnitude = magnitude;
    }

    private void LateUpdate()
    {
        transform.position = player.position + offset;

        if(shakeTime > 0f)
        {
            transform.position += Random.insideUnitSphere * shakeMagnitude;
            shakeTime -= Time.deltaTime;
        }

    }
}
