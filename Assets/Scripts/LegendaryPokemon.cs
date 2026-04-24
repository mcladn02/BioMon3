using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LegendaryPokemon : MonoBehaviour, IPointerClickHandler
{
    public string rarity, species, type1, type2, height, clickedButton;
    public int dexNumber;
    public float weight;
    public Image pokemonImage;
    public Sprite virizionImage, rayquazaImage;
    private Vector3 mousePos;
    private Vector2 twoDimMousePos, temp2DMousePos;
    public RectTransform pokemonLocation;
    public Boolean currentlyMoving, toggleFollow;
    private float speed = 100f;
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            GetCoordinates();

        }


        //If already moving, continue to move towards clicked location
        if (currentlyMoving == true)
        {
            float step = speed * Time.deltaTime;
            pokemonLocation.position = Vector2.MoveTowards(pokemonLocation.position, twoDimMousePos, step);
        }
        //Check if Pokemon is very close to clicked location; if so, stop moving
        if (Vector2.Distance(pokemonLocation.position, twoDimMousePos) < 0.001f)
        {
            currentlyMoving = false;
        }
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (toggleFollow)
        {
            toggleFollow = false;
        }
        else
        {
            toggleFollow = true;
        }
    }
    public void DecideSpecies()
    {
        pokemonLocation = GetComponent<RectTransform>();
        currentlyMoving = false;
        toggleFollow = false;
        rarity = "Legendary";
        int decide = UnityEngine.Random.Range(0, 2);
        switch (decide)
        {
            case 0:
                species = "Virizion";
                type1 = "Grass";
                type2 = "Fighting";
                height = "6'07";
                weight = 440.9f;
                dexNumber = 0640;
                pokemonImage.sprite = virizionImage;
                break;
            case 1:
                species = "Rayquaza";
                type1 = "Dragon";
                type2 = "Flying";
                height = "23'00";
                weight = 455.2f;
                dexNumber = 0384;
                pokemonImage.sprite = rayquazaImage;
                break;
        }
        print(decide + " " + species);
    }
    private void GetCoordinates()
    {
        //Get mouse input and convert to 2D position
        mousePos = Input.mousePosition;
        temp2DMousePos = mousePos;

        if (!currentlyMoving && toggleFollow)
        {
            twoDimMousePos = temp2DMousePos;
            currentlyMoving = true;
        }

        //+ x scale = turned left
        //- x scale = turned right
        //If move right
        if (twoDimMousePos.x > pokemonLocation.position.x)
        {
            //If turned left
            if (pokemonLocation.localScale.x > 0f)
            {
                pokemonLocation.localScale = new Vector3(pokemonLocation.localScale.x * -1, pokemonLocation.localScale.y, pokemonLocation.localScale.z);
            }
            //If already turned right, stay same orientation
            //If move left
        }
        else
        {
            //If turned right
            if (pokemonLocation.localScale.x < 0f)
            {
                pokemonLocation.localScale = new Vector3(pokemonLocation.localScale.x * -1, pokemonLocation.localScale.y, pokemonLocation.localScale.z);
            }
        }

    }
    public void disableFollow()
    {
        toggleFollow = false;
    }
    public void enableFollow()
    {
        toggleFollow = true;
    }
}
