using UnityEngine;
public class RollBallProjectile : MonoBehaviour
{
    [SerializeField] float lifetime=6f;
    [SerializeField] float stunDuration=1.25f;
    void Start(){Destroy(gameObject,lifetime);}
    void OnCollisionEnter(Collision collision)
    {
        var player=collision.collider.GetComponentInParent<RollABallController>();
        if(player)player.ApplyProjectileHit(stunDuration);
        Destroy(gameObject);
    }
}