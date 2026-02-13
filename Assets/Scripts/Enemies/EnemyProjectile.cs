using UnityEngine;

public class EnemyProjectile : EnemyDamage
{
    [SerializeField] private float speed;
    [SerializeField] private float resetTime;

    private float lifetime;
    private Vector2 direction;


    public void ActivateProjectile()
    {
        lifetime = 0;
        gameObject.SetActive(true);
    }
    public void SetDirection(Vector2 _direction)
    {
        direction = _direction.normalized;

        // Rotate arrow to face movement direction
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }



    private void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);


        lifetime += Time.deltaTime;
        if (lifetime > resetTime)
            gameObject.SetActive(false);
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision); // ?? DAMAGE HAPPENS HERE

        gameObject.SetActive(false);      // ?? arrow disappears
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        gameObject.SetActive(false);
    }
}
