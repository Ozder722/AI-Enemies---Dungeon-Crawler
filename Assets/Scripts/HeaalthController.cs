using UnityEngine;
using UnityEngine.SceneManagement;

using UnityEngine.UI;

public abstract class HealthController : MonoBehaviour
{
    public float health;
    public float maxHealth;

    [SerializeField] private Slider healthText;

    //[SerializeField] private Slider healthText;
    private void Start()
    {
        health = maxHealth;
        if (healthText != null)
        {
            healthText.maxValue = maxHealth;
        }
        UpdateHealth(0);
    }

    public virtual void UpdateHealth(int d)
    {
        
        health -= d;
        if (healthText != null)
        {
            healthText.value = health;
        }
        
    }


}

