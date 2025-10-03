using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DodgeRoll : MonoBehaviour
{
    private Movement2D move; // Calling the player movement script
    bool roll = false;
    public int coolDownTime = 3;
    [SerializeField] float boost = 30f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        move = GetComponent<Movement2D>();
    }

    // Update is called once per frame
    void Update()
    {
       if (Input.GetKeyDown(KeyCode.Mouse1)) //Check if right mouse button is pressed
        {
            Debug.Log("rightclick");

            if (!roll) //Checks if actively pressing right click and sets it to true if so
            {
                Debug.Log("rolling");
                roll = true;
                Dodge();
            }
        }
    }

    void Dodge() //Dash method that changes speed of player
    {
        move.Dodger(boost);
        StartCoroutine(CoolDown());
    }

    IEnumerator CoolDown()
    {
        yield return new WaitForSeconds(.1f); //Duration of the dash/speed boost

        float sD = boost - (boost * 2); //Local variable used to stop the dash
        move.Dodger(sD);
        Debug.Log("coroutine accomplished");

        yield return new WaitForSeconds(coolDownTime);

        roll = false; //reset the dash to be able to dash once again
    }
}
