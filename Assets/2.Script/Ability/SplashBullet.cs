using UnityEngine;

public class SplashBullet : MonoBehaviour
{
    public Vector3 direction;
    public float speed;
    public int damage;
    public string color;


    public void Update()
    {
        //direction 방향으로 총알을 쏘기
        transform.position += direction * Time.deltaTime * speed;


        RaycastHit[] hits = Physics.RaycastAll(transform.position, direction, Time.deltaTime * speed, LayerMask.GetMask("Enemy"));


        if (hits.Length <= 0)
            return;


        Enemy enemy = hits[0].collider.gameObject.GetComponent<Enemy>();



        Debug.Log("충돌1");
        //Destroy(gameObject);
        gameObject.SetActive(false);

        //구 범위
        Collider[] cols = Physics.OverlapSphere(enemy.transform.position, 3, LayerMask.GetMask("Enemy"));
        for (int i = 0; i < cols.Length; i++)
        {
            cols[i].GetComponent<Enemy>().TakeDamage(1);
        }

        if (color != enemy.color)
            return;

        Debug.Log("충돌2");



    }



    public void Fire(Vector3 dir)
    {
        direction = dir;

    }

    public void SetColor(Color c, string colorCode)
    {
        GetComponent<MeshRenderer>().materials[0].color = c;
        color = colorCode;
    }
}
