using UnityEngine;
using System.Collections;

public class grCheckinMenu : MonoBehaviour {

	public bool fall = false;

	// Use this for initialization
	void Start () {
	}
	
	void OnTriggerEnter2D (Collider2D col) {
		if (col.gameObject.tag == "Rocks") {
			Controller.instance.speed = 0; 
			Controller.instance.jumps = 0; 
			Controller.instance.r2bd.gravityScale = 0; 
			Controller.instance.dead = true;
			Controller.instance.PlayDeadSound ();
		} else if (col.gameObject.tag == "Coins") {
			Controller.instance.ground = false;
			Destroy (col.gameObject);
			Controller.instance.jumpSound.PlayOneShot (Controller.instance.coinsound);
			Controller.instance.GetScore ();
		} else if (col.gameObject.tag == "DeadLine" && fall == false && Controller.instance.falled == false) {
			fall = true;
			Controller.instance.ground = false;
			Controller.instance.FallingDead ();
		} else if (col.gameObject.tag == "icePlat") {
			fall = true;
			Controller.instance.ground = true;
			Controller.instance.speed = 4; 
		} else {
			Controller.instance.ground = true;
			Controller.instance.speed = 1.8f; 
		}
	}
	void OnTriggerStay2D (Collider2D col) {
		if (col.gameObject.tag == "Rocks") {
			Controller.instance.speed = 0; 
			Controller.instance.jumps = 0; 
			Controller.instance.r2bd.gravityScale = 0; 
			Controller.instance.dead = true;
			Controller.instance.PlayDeadSound ();
		} else if (col.gameObject.tag == "Coins") {
			Controller.instance.ground = false;
			Destroy (col.gameObject);
			Controller.instance.jumpSound.PlayOneShot (Controller.instance.coinsound);
			Controller.instance.GetScore ();
		} else if (col.gameObject.tag == "DeadLine" && fall == false && Controller.instance.falled == false) {
			fall = true;
			Controller.instance.ground = false;
			Controller.instance.FallingDead ();
		} else {
			Controller.instance.ground = true;
		}
		
	}
	void OnTriggerExit2D (Collider2D col) {
		Controller.instance.ground = false;
	}
}
