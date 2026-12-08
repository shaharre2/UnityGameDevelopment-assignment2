using UnityEngine;
using TMPro;

public class CombatUI : MonoBehaviour
{
    public Health playerhealth;
    public Health enemyhealth;
    public TMP_Text resulttext;

    void Start()
    {
        // hide result text at game start
        if (resulttext != null)
        {
            resulttext.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (resulttext == null)
        {
            return;
        }

        // show you lose or you won when health reaches zero
        if (playerhealth != null && playerhealth.IsDead)
        {
            resulttext.text = "You Lose";
            resulttext.gameObject.SetActive(true);
        }
        else if (enemyhealth != null && enemyhealth.IsDead)
        {
            resulttext.text = "You Won";
            resulttext.gameObject.SetActive(true);
        }
    }
}