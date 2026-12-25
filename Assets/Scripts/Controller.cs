using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;
using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using TMPro;

public class Controller : MonoBehaviour {

	public static Controller instance;

	public Rigidbody2D r2bd;
	public Animator anim;
	public GameObject player;

	public float speed;
	public float jumps;
	public float jumpb;
	public bool ground;
	public bool dead;
	public float jumpsp;

	public bool muted;
	public Graphic speaker;
	public Graphic pausebtn;
	public bool Paused;

	public AudioSource jumpSound;
	public AudioClip smjumpsound, bgjumpsound, deadSound, coinsound, gameoversound, nextlvsound;

	public static int level, score, lives;

	public TextMeshProUGUI levelText, liveText, GOBoardText, scoreText, warnText;

	public GameObject rightArrow, upArrow, PauseText, PauseBtn, ExitBoard, ExitLvBtn, GmOvBoard;

	public Animator GmOvAnim;
	public bool deadOV;
	public bool diddeadsound = false;
	public bool leveled = false;
	public bool falled = false;
	public GameObject ShopBoard, GameBTTT, Rocks;
	GameObject promoAds;

	void Awake () {
		instance = this;
	}

	// Use this for initialization
	void Start () {
		player = GameObject.Find ("Player");
		r2bd = GameObject.Find ("Player").GetComponent<Rigidbody2D> ();
		anim = GameObject.Find ("Player").GetComponent<Animator> ();
		promoAds = GameObject.Find ("PromoAds");

		jumpSound = GetComponent<AudioSource> ();

		jumpb = jumps * 1.22f;
		dead = false;
		Paused = false;
		deadOV = false;

		if (SceneManager.GetActiveScene ().name != "Loading" && SceneManager.GetActiveScene ().name != "Menu" && SceneManager.GetActiveScene ().name != "Level1") {
			jumpSound.PlayOneShot (nextlvsound, 0.5f);
		}

		if (SceneManager.GetActiveScene ().name != "Menu") {

			setLevel ();
			setScore ();
			setLives ();
			PauseBtn.GetComponent<Toggle> ().onValueChanged.AddListener ((pause) => {
				OnChangePause(pause);
			});
			GmOvAnim = GmOvBoard.GetComponent<Animator> ();
		}

		if (SceneManager.GetActiveScene ().name == "Level1") {
			warnText.text = "Jump to Avoid Obstacles";
			HideText ();
		}

		if (SceneManager.GetActiveScene ().name == "Menu") {
			GameObject.FindGameObjectWithTag ("MuteBtn").GetComponent<Toggle> ().onValueChanged.AddListener ((muted) => {
				OnChangeMute(muted);
			});
		}		

	}
	
	// Update is called once per frame
	void Update () {
		if (player && player.activeSelf) {
			anim.SetBool ("Ground", ground);
			anim.SetFloat ("JumpSp", jumpsp);
			anim.SetBool ("Dead", dead);
		} 

		if (SceneManager.GetActiveScene ().name != "Menu") {
			GmOvAnim.SetBool ("DeadOV", deadOV);
		}

		if (score <= 0) {
			score = 0;
		} 

		if (lives <= 0) {
			lives = 0;
		}

		if (SceneManager.GetActiveScene ().name == "WinGame") {
			PauseBtn.SetActive (false);
			ExitLvBtn.SetActive (false);
		}
	}

	void FixedUpdate () {
		if (player) {
			r2bd.transform.Translate (Vector2.right * speed * Time.deltaTime, Space.World);
		}

		// //////////////////////// This From Menu Scene

		if (SceneManager.GetActiveScene ().name == "Menu") {

			if (ground && r2bd.transform.position.x >= -3.53f && r2bd.transform.position.x <= -3.48) {
				jumpsp = jumps;
				r2bd.velocity = new Vector2 ((speed - 0.2f) * Time.deltaTime, jumps);
			} else if (ground && r2bd.transform.position.x >= 1f && r2bd.transform.position.x <= 1.2) {
				jumpsp = jumpb;
				r2bd.velocity = new Vector2 ((speed + 1.5f) * Time.deltaTime, jumpb);
			}

			if (player && r2bd.transform.position.x >= 9.6f) {
				repositionPlayer ();
			}

			#if UNITY_ANDROID
			if(Input.GetKeyDown(KeyCode.Escape))
			{	
				PlayerPrefs.Save ();
				Application.Quit();
				// or ask to quit
			}
			#endif
		}

		// //////////////////////// End of Menu Scene

		else if (SceneManager.GetActiveScene ().name == "Level1") {

			if (player && ground && r2bd.transform.position.x >= -3.95f) {
				rightArrow.SetActive (true);
			} 
			if (player && ground && r2bd.transform.position.x >= -2.7f) {
				rightArrow.SetActive (false);
			}
			if (player && ground && r2bd.transform.position.x >= -0.1f) {
				upArrow.SetActive (true);
			}
			if (player && ground && r2bd.transform.position.x >= 2.7f) {
				upArrow.SetActive (false);
			} 

			if (player && ground && r2bd.transform.position.x >= -3.55f && r2bd.transform.position.x <= -3.45f) {
				speed = 0;
			} else if (player && ground && r2bd.transform.position.x >= 1.06f && r2bd.transform.position.x <= 1.08f) {
				speed = 0;
			}

			if (player && ground && dead == false && Input.GetKey (KeyCode.RightArrow)) {
				smallJump ();
			} else if (player && ground && dead == false && Input.GetKey (KeyCode.UpArrow)) {
				bigJump ();
			} 

			if (player && leveled == false && r2bd.transform.position.x >= 8.35f) {
				GoNextLevel ();
			} 

			#if UNITY_ANDROID
			if(Input.GetKeyDown(KeyCode.Escape))
			{
				ShowExitBoard();
			}
			#endif

		} else if (SceneManager.GetActiveScene ().name == "WinGame") {
			PauseBtn.SetActive (false);
			ExitLvBtn.SetActive (false);

		} else {
			if (player && ground && dead == false && Input.GetKey (KeyCode.RightArrow)) {
				smallJump ();
			} else if (player && ground && dead == false && Input.GetKey (KeyCode.UpArrow)) {
				bigJump ();
			}

			if (player && leveled == false && r2bd.transform.position.x >= 8.7f) {
				GoNextLevel ();
			} 

			#if UNITY_ANDROID
			if(Input.GetKeyDown(KeyCode.Escape))
			{
				ShowExitBoard();
			}
			#endif
		}
	}

	//Player Jump Up 
	public void smallJump () {
		if (falled == false) {
			speed = 1.8f;
			jumpsp = jumps;
			r2bd.velocity = new Vector2 ((speed - 0.2f) * Time.deltaTime, jumps);
			jumpSound.PlayOneShot (smjumpsound);
			ground = false;
		}
	}

	public void bigJump () {
		if (falled == false) {
			speed = 1.8f;
			jumpsp = jumpb;
			r2bd.velocity = new Vector2 ((speed + 1.5f) * Time.deltaTime, jumpb);
			jumpSound.PlayOneShot (bgjumpsound);
			ground = false;
		}
	}

	public void setLives() {
		liveText.text = lives.ToString ();
	}

	public void setScore() {
		scoreText.text = "SCORE: " + score.ToString ();
		GOBoardText.text = "SCORE: " + score.ToString ();
	}

	public void setLevel() {
		if (SceneManager.GetActiveScene ().name == "WinGame") {
			levelText.text = "Win";
		} else {
			levelText.text = "LEVEL: " + level.ToString ();
		}
	}

	// //////////////////////// This From Level1 Scene
	public void HideText() {
		StartCoroutine (HideWarnText ());
	}

	IEnumerator HideWarnText() {
		yield return new WaitForSeconds (2f);
		warnText.text = "";
	}

	void OnChangePause (bool pause) {
		if (pausebtn != null) {
			pausebtn.enabled = !Paused;
			PauseText.SetActive (Paused);
			ExitLvBtn.SetActive (!Paused);
		}
	}

	public void PauseGame() {
		Paused = !Paused;
		Time.timeScale = Paused ? 0 : 1;
	}

	// //////////////////////// This From Menu Scene

	void repositionPlayer () {
		r2bd.transform.position = new Vector3 (-9.2f, -2.03f, -7.15f);
	}

	public void MuteSound() {
		muted = !muted;
		AudioListener.volume =  muted ? 0 : 1;
	}

	void OnChangeMute(bool muted) {
		if (speaker != null) {
			speaker.enabled = !muted;
		}
	}

	public void ShowShopBoard () {
		ShopBoard.SetActive (true);
		GameBTTT.SetActive (false);
		Rocks.SetActive (false);
		player.SetActive (false);

	}

	public void CloseShopBoard() {
		SceneManager.LoadScene (SceneManager.GetActiveScene ().buildIndex);
	}

	// //////////////////////// End of Menu Scene

	public void GetScore() {
		jumpSound.PlayOneShot (coinsound, 0.1f);
		score += 5;
		setScore ();
	}

	public void PlayDeadSound () {
		if (player && diddeadsound == false) {
			diddeadsound = true;
			jumpSound.PlayOneShot (deadSound);
			StartCoroutine (PlayerDead ());
		}
	}

	IEnumerator PlayerDead() {
		yield return new WaitForSeconds (1f);
		Destroy (player);
		yield return new WaitForSeconds (0.5f);
		if (lives <= 1) {
			lives--;
			GoGameOver ();
		} else if (lives > 1) {
			StillAlive ();
			lives--;
		}
	}

	public void FallingDead() {
		falled = true;
		StartCoroutine (GoFallDead ());
	}

	IEnumerator GoFallDead() {
		yield return new WaitForSeconds (0.5f);
		Destroy (player);
		if (lives <= 1) {
			lives--;
			GoGameOver ();
		} else if (lives > 1) {
			StillAlive ();
			lives--;
		}
	}

	public void ShowExitBoard() {
		ExitBoard.SetActive (true);
		PauseBtn.SetActive (false);
		ExitLvBtn.SetActive (false);
		Time.timeScale = 0;
		player.SetActive (false);
	}

	public void HideExitBoard() {
		ExitBoard.SetActive (false);
		PauseBtn.SetActive (true);
		ExitLvBtn.SetActive (true);
		player.SetActive (true);
		Time.timeScale = 1;
	}

	public void StillAlive() {
		SceneManager.LoadScene (SceneManager.GetActiveScene ().buildIndex);
		score -= 5;
		if (score <= 0) {
			score = 0;
		}
	}

	void GoGameOver() {
		deadOV = true;
		liveText.text = "0";
		PauseBtn.SetActive (false);
		ExitLvBtn.SetActive (false);
		jumpSound.PlayOneShot (gameoversound);
		//PlayerPrefs.DeleteAll ();
        //if (promoAds) {
        //Ads.ad.ShowInterstitialAds ();
        //}
        AdServerManager.Instance.showInterstial();
	}

	public void GameOverRePlay() {
		score = 0; 
		lives = 1;
		level = PlayerPrefs.GetInt("level");
        StartCoroutine(Goscene());
    }

	public void GoScene1 () {
		if (PlayerPrefs.HasKey ("lives")) {
            score = 0;
            level = 1;
			lives = PlayerPrefs.GetInt ("lives");
			StartCoroutine (Goscene ());
		} else {
            score = 0;
            lives = 1;
			level = 1;
			StartCoroutine (Goscene ());
		}
        Debug.Log("Go scene 1");
	}

	IEnumerator Goscene() {
		yield return new WaitForSeconds(0.5f);
        Debug.Log("Level in pref"+ PlayerPrefs.GetInt("level", 1));
        SceneManager.LoadScene("Level" + PlayerPrefs.GetInt("level",1));
	}

	public void GameOverBackMenu() {
		StartCoroutine(GOBackMenu());
	}

	IEnumerator GOBackMenu() {
		PlayerPrefs.Save ();
		yield return new WaitForSeconds(0.3f);
		SceneManager.LoadScene ("Menu");
        Debug.Log("Go Back Menu");
	}

	public void ExittoMenu() {
		StartCoroutine(Exit2Menu());
	}

	IEnumerator Exit2Menu() {
		Time.timeScale = 1;
        //if (promoAds) {
        //	Ads.ad.ShowInterstitialAds ();
        //}
        AdServerManager.Instance.showInterstial();
        yield return new WaitForSeconds(0.5f);
		SceneManager.LoadScene ("Menu");
	}

	public void GoNextLevel() {
		leveled = true;
		level += 1;
		score += 7;
		PlayerPrefs.SetInt ("score", score);
		PlayerPrefs.SetInt ("level", level);
		PlayerPrefs.SetInt ("lives", lives);
		PlayerPrefs.Save ();
		SceneManager.LoadScene (level + 1);
	}

	public void ContinueGame() {
		if (PlayerPrefs.HasKey ("level")) {
			level = PlayerPrefs.GetInt ("level");
			score = PlayerPrefs.GetInt ("score");
			lives = PlayerPrefs.GetInt ("lives");
			SceneManager.LoadScene (level + 1);
		} else {
			GoScene1 ();
		}
	}

	public void ExitOurGame(){
		PlayerPrefs.Save ();
		Application.Quit ();
		Debug.Log ("Did Exit");
	}

	public void GotoURL() {
		#if UNITY_ANDROID
		Application.OpenURL("https://play.google.com/store/apps/developer?id=GrmrK");
		#endif

		#if UNITY_IOS
		Application.OpenURL("");
		#endif
	}
}