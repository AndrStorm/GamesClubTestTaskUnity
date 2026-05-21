using System;
using UnityEngine;
using UnityEngine.UI;
using Ad;

public class LanguageChanger : MonoBehaviour
{
	
	public GameObject Pn_Exit;
	private int reklamacount = 0;

	private void Awake()
	{
		LanguageHandler.OnLanguageChanged += ApplyLanguage;
	}

	private void OnDestroy()
	{
		LanguageHandler.OnLanguageChanged -= ApplyLanguage;
	}
	
	private void ApplyLanguage()
	{
		if (LanguageHandler.language == LanguageType.English) 
		{GameObject.Find ("TextDino").GetComponent<Text>().text="Dinosaur puzzles";}
		else { GameObject.Find ("TextDino").GetComponent<Text>().text=$"Пазлы динозавры"; }
	}

	
	
	void Start()
	{
		ApplyLanguage();
		reklamacount=PlayerPrefs.GetInt ("RekCount", 1);

		if (reklamacount>1){ 	
			AdHandler.instance.ShowInterstitialAd();
			AdHandler.instance.ShowBanner(true);
			//GameAnalytics.gameAnalytics.InterstitialAd();
			//print("показываем рекламу reklamacount"+reklamacount);
		} 
		reklamacount++;
		PlayerPrefs.SetInt ("RekCount", reklamacount); 
	}
	
	void Update() 
	{
		if (Input.GetKeyDown (KeyCode.Escape)) {
			if (Pn_Exit.activeSelf == true)  {
				Pn_Exit.SetActive (false);
			} else { Pn_Exit.SetActive (true);} }
	}
	
	private void OnGUI()
	{
		if  (LanguageHandler.language == LanguageType.English)  {GetComponent<Text>().text = "EN";}
		else  {GetComponent<Text>().text = "RU";}
	}
	
	
	public void ChangeLanguage()
	{
		LanguageHandler.language = LanguageHandler.language == LanguageType.English
			? LanguageType.Russian : LanguageType.English;
	}
	
	public void Rate()
	{
		//PlayerPrefs.SetInt ("reklama", 1);
		//if (NewBanner!=null) NewBanner.Hide();
		Application.OpenURL("https://play.google.com/store/apps/details?id=com.Mamapapa.Dino");
		
		//	AppQuit();
	}
	public void onOpenWeb (string site)
	{
		Application.OpenURL (site);
	}
	
	public void Exit()
	{
		Application.Quit();
		//BigBanner.OnAdLoaded += OnBigBannerLoaded;
		//while (!BigBanner.IsLoaded()) {
		//yield return null;
		//}

	}
	
}

