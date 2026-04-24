using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Tutorial : MonoBehaviour
{
    private int control;
    public TextMeshProUGUI dialogueTxt;
    public GameObject dialogueBox, arrowBox, explanationPanel, forestExplanation;
    public AudioSource clickEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        setUp();
    }

    private void setUp()
    {
        dialogueBox.SetActive(true);
        arrowBox.SetActive(true);
        explanationPanel.SetActive(false);
        forestExplanation.SetActive(false);
        control = 0;
        dialogueTxt.text = "Hello, and welcome to the world of Pokemon!";
    }

    public void arrowClicked()
    {
        if (control == 0)
        {
            dialogueTxt.text = "My name is Professor Birch.";
        }
        if (control == 1)
        {
            dialogueTxt.text = "I research Pokemon habitats.";
        }
        if (control == 2)
        {
            dialogueTxt.text = "Recent human activity has scared Pokemon away.";
        }
        if (control == 3)
        {
            dialogueTxt.text = "I need your help to attract them back to their homes.";
        }
        if (control == 4)
        {
            dialogueTxt.text = "You can do this by growing berry trees.";
        }
        if (control == 5)
        {
            dialogueBox.SetActive(false);
            explanationPanel.SetActive(true);
        }
        if (control == 6)
        {
            dialogueTxt.text = "You can use these berries to bring Pokemon back!";
            dialogueBox.SetActive(true);
            explanationPanel.SetActive(false);
        }
        if (control == 7)
        {
            dialogueBox.SetActive(false);
            forestExplanation.SetActive(true);
        }
        if (control == 8)
        {
            dialogueTxt.text = "Are you ready? Let's go!";
            dialogueBox.SetActive(true);
            forestExplanation.SetActive(false);
        }
        if (control == 9)
        {
            SceneManager.LoadScene("Main Menu");
        }
        clickEffect.Play();
        control++;
    }
}
