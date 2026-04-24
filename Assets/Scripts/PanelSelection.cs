using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PanelSelection : MonoBehaviour
{
    public Button rightArrow, leftArrow, forest, farm, tundra, sea, desert;
    public AudioSource buttonClick;
    public TextMeshProUGUI currentImage;
    private int currentPanel;
    public static int numOran = 1;
    public static int numLeppa = 0;
    public static int numLum = 0;
    public static int numWiki = 0;
    public static int numChilan = 0;
    public static int numEnigma = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetUp();
    }

    public void RightArrow()
    {
        buttonClick.Play();
        //Currently on farm panel, switch to forest
        if (currentPanel == 0)
        {
            forest.GameObject().SetActive(true);
            farm.GameObject().SetActive(false);
            currentPanel = 1;
            currentImage.text = "Forest";
            //Currently on forest panel, swtich to farm
        }
        else if (currentPanel == 1)
        {
            forest.GameObject().SetActive(false);
            farm.GameObject().SetActive(true);
            currentPanel = 0;
            currentImage.text = "Farm";
        }
    }

    /*
    public void LeftArrow()
    {
        //Currently on forest panel, switch to desert
        if (currentPanel == 0)
        {
            forest.GameObject().SetActive(false);
            desert.GameObject().SetActive(true);
            currentPanel = 4;
            //Currently on desert panel, swtich to sea
        }
        else if (currentPanel == 4)
        {
            desert.GameObject().SetActive(false);
            sea.GameObject().SetActive(true);
            currentPanel = 3;
            //Currently on sea, switch to tundra
        }
        else if (currentPanel == 3)
        {
            sea.GameObject().SetActive(false);
            tundra.GameObject().SetActive(true);
            currentPanel = 2;
            //Currently on tundra, switch to farm
        }
        else if (currentPanel == 2)
        {
            tundra.GameObject().SetActive(false);
            farm.GameObject().SetActive(true);
            currentPanel = 1;
        }
        else
        {
            farm.GameObject().SetActive(false);
            forest.GameObject().SetActive(true);
            currentPanel = 0;
        }
    }
    */

    //Show/hide appropriate elements and initalize panel count variable
    public void SetUp()
    {
        forest.gameObject.SetActive(false);
        farm.gameObject.SetActive(true);
        tundra.gameObject.SetActive(false);
        sea.gameObject.SetActive(false);
        desert.gameObject.SetActive(false);
        currentPanel = 0;
        currentImage.text = "Farm";
    }

    public void ForestClick()
    {
        SceneManager.LoadScene("Forest Scene 2");
    }

    public void FarmClick()
    {
        SceneManager.LoadScene("Farm Scene");
    }
}
