using System;
using UnityEngine;
//using UnityEngine.Windows.Speech;
using UnityEngine.EventSystems;

public class MovePokemon : MonoBehaviour, IPointerClickHandler
{
    private Vector3 mousePos;
    private Vector2 twoDimMousePos, temp2DMousePos;
    private RectTransform pokemonLocation;
    public Boolean currentlyMoving, toggleFollow;
    private float speed = 100f;
    void Start()
    {
        pokemonLocation = GetComponent<RectTransform>();
        currentlyMoving = false;
        toggleFollow = true;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            GetCoordinates();
            /*
            //If Pokemon is not already moving
            if (currentlyMoving == false)
            {
                GetCoordinates();
                currentlyMoving = true;
            }
            */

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
                pokemonLocation.localScale = new Vector3(pokemonLocation.localScale.x * -1, pokemonLocation.localScale.y,  pokemonLocation.localScale.z);
            }
            //If already turned right, stay same orientation
        //If move left
        } else
        {
            //If turned right
            if (pokemonLocation.localScale.x < 0f)
            {
                pokemonLocation.localScale = new Vector3(pokemonLocation.localScale.x * -1, pokemonLocation.localScale.y, pokemonLocation.localScale.z);
            }
        }

    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (toggleFollow)
        {
            toggleFollow = false;
        } else
        {
            toggleFollow = true;
        }
    }
}
