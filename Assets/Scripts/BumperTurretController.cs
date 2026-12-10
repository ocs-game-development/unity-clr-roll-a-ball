using UnityEngine;
public class BumperTurretController : MonoBehaviour
{
    [SerializeField] Transform muzzle;
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] float shotInterval=.5f;
    [SerializeField] float turnStep=30f;
    [SerializeField] float projectileSpeed=7f;
    float nextShot;

    public void Configure(Transform muzzleTransform,GameObject projectile,float interval,float step,float speed)
    {
        muzzle=muzzleTransform;projectilePrefab=projectile;shotInterval=interval;turnStep=step;projectileSpeed=speed;
    }

    void OnEnable(){nextShot=Time.time+shotInterval;}

    void Update()
    {
        if(Time.time<nextShot)return;
        nextShot=Time.time+shotInterval;
        transform.Rotate(Vector3.up,turnStep,Space.World);
        Fire();
    }

    void Fire()
    {
        if(!muzzle||!projectilePrefab)return;
        Vector3 direction=transform.forward.normalized;
        var projectile=Instantiate(projectilePrefab,muzzle.position+direction*.22f,Quaternion.LookRotation(direction,Vector3.up));
        var body=projectile.GetComponent<Rigidbody>();
        if(body)body.linearVelocity=direction*projectileSpeed;
        var projectileColliders=projectile.GetComponentsInChildren<Collider>();
        foreach(var own in GetComponentsInChildren<Collider>())
            foreach(var shot in projectileColliders)
                Physics.IgnoreCollision(own,shot,true);
    }
}