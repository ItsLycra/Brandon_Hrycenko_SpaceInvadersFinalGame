using UnityEngine;

public class ProjectileMovement : MonoBehaviour
{
    public float projectileSpeed = 10f;

    void Update()
    {
        transform.position += Vector3.up * projectileSpeed * Time.deltaTime;

        if(transform.position.y > 6f)
        {
            Destroy(gameObject);
        }

    }
    void OnTriggerEnter2D(Collider2D other)
    {

        Debug.Log("Projectile touched:"+ other.name);
        if (other.CompareTag("Alien"))
        {
            GameController.Instance.AddScore(100);
            Destroy(other.gameObject);
            Destroy(gameObject);
         
        }
        else if (other.CompareTag("Barrier"))
        {
            Destroy(gameObject);
        }
       
    }

}
