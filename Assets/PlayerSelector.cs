using UnityEngine;
using TMPro;

public class PlayerSelector : MonoBehaviour
{
    public TMP_Dropdown dropdown;
    public GameObject player1;
    public GameObject player2;

    public void ChangePlayer()
    {
        if (dropdown.value == 0)
        {
            player1.SetActive(true);
            player2.SetActive(false);
        }
        else
        {
            player1.SetActive(false);
            player2.SetActive(true);
        }
    }
}