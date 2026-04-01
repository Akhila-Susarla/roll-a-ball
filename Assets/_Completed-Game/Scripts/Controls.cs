using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Controls : MonoBehaviour
{
	 public Text countText;
	 public Text winText;

     private Rigidbody rb;
	 private int count;
	 public float speed;

     void Start ()
    {
		rb = GetComponent<Rigidbody>();
		count = 0;
		SetCountText ();
		winText.text = "";
    }

     void FixedUpdate ()
    {
		 float moveHorizontal = Input.GetAxis ("Horizontal");
	     float moveVertical = Input.GetAxis ("Vertical");
	
	     Vector3 movement = new Vector3 (moveHorizontal, 0.0f, moveVertical);

	     rb.AddForce (movement * speed);
    }

     void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Cube"))
		{
			 other.gameObject.SetActive (false);
			 count = count + 1;
			 SetCountText ();
			
		}
		if (other.gameObject.CompareTag("Capsule"))
		{
			other.gameObject.SetActive (false);
			count = count + 2;
			SetCountText ();
		}
    }

	void SetCountText ()
	{
         countText.text = "Count: " + count.ToString ();
		 if (count >= 17)
		 {
		     winText.text = "You Win!";
		 }
	}
}
