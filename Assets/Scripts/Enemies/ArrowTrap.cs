using UnityEngine;

public class ArrowTrap : MonoBehaviour
{
    public enum ShootDirection
    {
        LeftToRight,
        RightToLeft,
        VerticalDown
    }


    [SerializeField] private ShootDirection shootDirection;

    [SerializeField] private float attackCooldown;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject[] arrows;

    private float cooldownTimer;

    private void Update()
    {
        cooldownTimer += Time.deltaTime;

        if (cooldownTimer >= attackCooldown)
            Attack();
    }

    private void Attack()
    {
        cooldownTimer = 0;

        int index = FindArrow();
        arrows[index].transform.position = firePoint.position;

        EnemyProjectile proj = arrows[index].GetComponent<EnemyProjectile>();

        // Set direction based on trap type
        switch (shootDirection)
        {
            case ShootDirection.LeftToRight:
                proj.SetDirection(Vector2.right);
                break;

            case ShootDirection.RightToLeft:
                proj.SetDirection(Vector2.left);
                break;

            case ShootDirection.VerticalDown:
                proj.SetDirection(Vector2.down);
                break;
        }

        proj.ActivateProjectile();
    }


    private int FindArrow()
    {
        for (int i = 0; i < arrows.Length; i++)
        {
            if (!arrows[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
}
