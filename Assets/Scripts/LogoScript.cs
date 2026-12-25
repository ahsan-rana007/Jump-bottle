using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class LogoScript : MonoBehaviour {

	private SpriteRenderer Logo;
	public float faded = 0f;
	private AudioSource logoSound;
	public AudioClip deadSound;

	// Use this for initialization
	void Start () {
		Logo = GetComponent<SpriteRenderer> ();	
		logoSound = GetComponent<AudioSource> ();
		Logo.color = new Color (1f, 1f, 1f, faded);
	}
	
	// Update is called once per frame
	void Update () {
		faded += 0.01f;
		Logo.color = new Color (1f, 1f, 1f, faded);
		if (faded >= 1f) {
			faded = 1f;
			GameObject.Find ("Player").GetComponent<Rigidbody2D> ().gravityScale = 1;
		}
	}

	public void OnCollisionEnter2D (Collision2D col) {
		logoSound.PlayOneShot (deadSound);
		StartCoroutine (GoMenu ());
	}

	IEnumerator GoMenu () {
		yield return new WaitForSeconds (1f);
		SceneManager.LoadScene ("Menu");
	}
}
