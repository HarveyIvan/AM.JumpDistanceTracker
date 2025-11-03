using UnityEngine;
using UnityEngine.Events;

public class SpyBackstab : MonoBehaviour
{
    [Header("References")]
    public Transform player;                 

    [Header("Rules")]
    public float caughtDistance = 2f;        
    [Range(1f, 179f)]
    public float backConeAngle = 70f;        
    public bool requireKey = false;          
    public KeyCode stabKey = KeyCode.E;

    [Header("Result")]
    public UnityEvent onBackstab;            

    void OnTriggerStay(Collider other)
    {
        if (player == null) return;
        if (!other.CompareTag("Player")) return;

        
        Vector3 spyPos = transform.position;
        Vector3 playerPos = player.position;
        Vector3 flatToPlayer = playerPos - spyPos; flatToPlayer.y = 0f;
        if (flatToPlayer.magnitude > caughtDistance) return;

        
        Vector3 spyForward = transform.forward; spyForward.y = 0f; spyForward.Normalize();
        Vector3 toPlayerDir = flatToPlayer.normalized;

        
        float threshold = -Mathf.Cos(backConeAngle * Mathf.Deg2Rad);
        float dot = Vector3.Dot(spyForward, toPlayerDir);
        if (dot > threshold) return; 

        
        if (requireKey && !Input.GetKeyDown(stabKey)) return;

        
        onBackstab?.Invoke();
        Debug.Log("Backstabbed the spy!");
    }

    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0, 0.2f);
        Gizmos.DrawWireSphere(transform.position, caughtDistance);
    }
}
