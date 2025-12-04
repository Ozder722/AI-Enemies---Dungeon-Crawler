using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : HealthController, IDamageAble
{

    public void TakeDamage(int Damage)
    {
        UpdateHealth(Damage);

        if (health <= 0f)
        {
            Invoke(nameof(PlayerRespawn), 0.5f);
        }
    }

    private void PlayerRespawn()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}





