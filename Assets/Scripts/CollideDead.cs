using UnityEngine;
using System.Collections;

public class CollideDead : MonoBehaviour {

	public bool fall = false;

	public void OnCollisionEnter2D (Collision2D col) {
		if (col.gameObject.tag == "Rocks") {
			Controller.instance.speed = 0; 
			Controller.instance.jumps = 0; 
			Controller.instance.r2bd.gravityScale = 0; 
			Controller.instance.dead = true;
		}
	}

	public void OnCollisionStay2D (Collision2D col) {
		if (col.gameObject.tag == "Rocks") {
			Controller.instance.speed = 0; 
			Controller.instance.jumps = 0; 
			Controller.instance.r2bd.gravityScale = 0; 
			Controller.instance.dead = true;
		}
	}

	public void OnCollisionExit2D (Collision2D col) {
		if (col.gameObject.tag == "Rocks") {
			Controller.instance.speed = 0; 
			Controller.instance.jumps = 0; 
			Controller.instance.r2bd.gravityScale = 0; 
			Controller.instance.dead = true;
		}
	}

	public void OnTriggerEnter2D (Collider2D coll) {
		if (coll.gameObject.tag == "Coins") {
			Destroy (coll.gameObject);
			Controller.instance.jumpSound.PlayOneShot (Controller.instance.coinsound);
			Controller.instance.GetScore ();
			Controller.instance.ground = false;
		} else if (coll.gameObject.tag == "DeadLine" && fall == false && Controller.instance.falled == false) {
			fall = true;
			Controller.instance.ground = false;
			Controller.instance.FallingDead ();
		}
	}

	public void OnTriggerStay2D (Collider2D coll) {
		if (coll.gameObject.tag == "Coins") {
			Destroy (coll.gameObject);
			Controller.instance.jumpSound.PlayOneShot (Controller.instance.coinsound);
			Controller.instance.GetScore ();
			Controller.instance.ground = false;
		} else if (coll.gameObject.tag == "DeadLine" && fall == false && Controller.instance.falled == false) {
			fall = true;
			Controller.instance.ground = false;
			Controller.instance.FallingDead ();
		}
	}

	public void KillPlayer() {
		Controller.instance.PlayDeadSound ();
	}
}
