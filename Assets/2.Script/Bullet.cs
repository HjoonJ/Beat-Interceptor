using UnityEngine;

public class Bullet : MonoBehaviour
{
    public Vector3 direction;
    public float speed;
    public int damage;
    void Start()
    {
        
    }

    public void Update()
    {
        //direction 방향으로 총알을 쏘기
        transform.position += direction * Time.deltaTime * speed;
        //1.Physics.OverlapSphere()
        //Collider[] cols = Physics.OverlapSphere(transform.position, 0.1f, LayerMask.GetMask("Enemy"));
        //if(cols.Length <=0)
        // return;

        //2. RaycastHit 쓰는 방법

        RaycastHit[] hits = Physics.RaycastAll(transform.position, direction, Time.deltaTime*speed, LayerMask.GetMask("Enemy"));

        //hits[0].point;  맞은 물체의 히트포인트
        //hits[0].normal; 법선 벡터, 부팆힌 표면에 대한 수직 방향
        //hits[0].collider.gameObject.GetComponent<Enemy>();
        //Vector2 reflectDir = Vector2.Reflect(direction, hits[0].normal); 반사각도
        if (hits.Length <= 0)
            return;
        hits[0].collider.gameObject.GetComponent<Enemy>().TakeDamage(damage);
        Destroy(gameObject);

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            other.gameObject.GetComponent<Enemy>().TakeDamage(damage);

            Destroy(gameObject);
        }
    }

    public void Fire(Vector3 dir)
    {
        direction = dir;

    }
}
