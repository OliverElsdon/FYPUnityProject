using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootAi : MonoBehaviour
{

    public int maxhp;
    public int hp;
    // Start is called before the first frame update
    void Start()
    {
        hp = maxhp;
    }

    public void TakeDamage(int dmg)
    {
        hp -= dmg;
        Debug.Log(hp);

        if (hp <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log($"[Die()] Called on {gameObject.name}");

        //disables all children to prevent lingering hitboxes
        foreach (var c in GetComponentsInChildren<Collider>())
            c.enabled = false;

        Debug.Log($"Camera: {Camera.main}");
        Debug.Log($"WeaponControl: {FindObjectOfType<WeaponControl>()}");
        Debug.Log($"TimeScale: {Time.timeScale}");

        Destroy(gameObject);

    }
}
