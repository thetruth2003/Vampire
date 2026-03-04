using UnityEngine;
using UnityEngine.UI;

public class player : MonoBehaviour
{
    [SerializeField] Transform swordtransform;
    [SerializeField] Transform orbiter;
    [SerializeField] float movespeed;
    [SerializeField] float orbitradius;
    [SerializeField] float orbiterspeed;

    public int maxHealth = 100;
    public int currentHealth;

    public int currentxp = 0;
    public int currentLevel = 1;
    public int xpPerLevel = 10;

    public int damage = 10;

    public Image healthBar;
    public GameObject deadPanel;

    public GameObject level3UpgradePanel;

    bool isDead = false;
    bool level3UpgradeShown = false;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();

        if (level3UpgradePanel != null)
            level3UpgradePanel.SetActive(false);

        UpdateLevel();
    }

    void Update()
    {
        if (isDead) return;
        if (Time.timeScale == 0f) return;

        float xAxis = Input.GetAxis("Horizontal");
        float yAxis = Input.GetAxis("Vertical");

        Vector3 velocity = Vector2.ClampMagnitude(new Vector2(xAxis, yAxis), 1);
        transform.position += velocity * movespeed * Time.deltaTime;

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;
        Vector2 sworddirection = mousePos - transform.position;

        if (swordtransform != null)
            swordtransform.up = sworddirection.normalized;

        orbitermovemnt();
    }

    void orbitermovemnt()
    {
        if (orbiter == null) return;

        Vector3 orbitpos = new Vector3(
            Mathf.Cos(Time.time * orbiterspeed),
            Mathf.Sin(Time.time * orbiterspeed),
            0
        ) * orbitradius;

        orbiter.position = transform.position + orbitpos;
    }

    public void takedamage(int somedamage)
    {
        if (isDead) return;

        currentHealth -= somedamage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthBar();

        if (currentHealth <= 0)
            dead();
    }

    void dead()
    {
        if (isDead) return;
        isDead = true;

        if (DeathCounter.Instance != null)
            DeathCounter.Instance.AddDeath();

        FindObjectOfType<MainMenuController>()?.GameOverShow();

        if (deadPanel != null)
            deadPanel.SetActive(true);

        Time.timeScale = 0f;
        gameObject.SetActive(false);
    }

    public void heal(int someheal)
    {
        if (isDead) return;

        currentHealth += someheal;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();
    }

    public void takeexp(int somexp)
    {
        if (isDead) return;

        currentxp += somexp;
        if (currentxp < 0) currentxp = 0;

        int oldLevel = currentLevel;
        UpdateLevel();

        if (currentLevel > oldLevel)
        {
            if (currentLevel >= 3 && !level3UpgradeShown)
            {
                level3UpgradeShown = true;
                OpenLevel3UpgradePanel();
            }
        }
    }

    void UpdateLevel()
    {
        currentLevel = (currentxp / xpPerLevel) + 1;
    }

    void UpdateHealthBar()
    {
        if (healthBar == null) return;
        healthBar.fillAmount = (float)currentHealth / maxHealth;
    }

    void OpenLevel3UpgradePanel()
    {
        if (level3UpgradePanel == null) return;
        level3UpgradePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void SelectHpUpgrade()
    {
        maxHealth += 10;
        currentHealth += 10;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();

        if (level3UpgradePanel != null)
            level3UpgradePanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void SelectDamageUpgrade()
    {
        damage += 10;

        if (level3UpgradePanel != null)
            level3UpgradePanel.SetActive(false);

        Time.timeScale = 1f;
    }
}