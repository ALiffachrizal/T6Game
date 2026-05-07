using System.Collections; 
using UnityEngine;
using TMPro; 

public class SpawnerAyam : MonoBehaviour
{
    public GameObject ayamPrefab;
    public Transform[] titikSpawn;

    [Header("Pengaturan Waktu")]
    public float waktuSpawn = 5f;       
    public float waktuNaikWave = 60f;   
    
    private float timerSpawn;
    private float timerWave;

    [Header("Informasi Wave")]
    public int jumlahAyamPerWave = 1;   
    public int maksimalAyam = 4;        
    public int waveSaatIni = 1;
    
    public int maksimalWave = 4; 

    [Header("Pengaturan UI Layar")]
    public TextMeshProUGUI teksWaveUI;   
    public TextMeshProUGUI teksTimerUI;  

    void Start()
    {
        
        int tingkatKesulitan = PlayerPrefs.GetInt("LevelKesulitan", 1); 

        if (tingkatKesulitan == 1) // EASY
        {
            jumlahAyamPerWave = 1;
            maksimalAyam = 4;
        }
        else if (tingkatKesulitan == 2) // MEDIUM
        {
            jumlahAyamPerWave = 2;
            maksimalAyam = 5; 
        }
        else if (tingkatKesulitan == 3) // HARD
        {
            jumlahAyamPerWave = 3;
            maksimalAyam = 6; 
        }


        timerSpawn = waktuSpawn;
        timerWave = waktuNaikWave;
        UpdateTeksUI(); 
    }

    void Update()
    {
        // 1. TIMER MUNCULIN AYAM
        timerSpawn -= Time.deltaTime;
        if (timerSpawn <= 0f)
        {
            StartCoroutine(SpawnAyamCoroutine());
            timerSpawn = waktuSpawn; 
        }

        // 2. TIMER NAIK LEVEL / WAVE
        timerWave -= Time.deltaTime;
        UpdateTeksUI();

        if (timerWave <= 0f)
        {
            NaikWave();
            timerWave = waktuNaikWave; 
        }
    }

    IEnumerator SpawnAyamCoroutine()
    {
        for (int i = 0; i < jumlahAyamPerWave; i++)
        {
            int titikAcak = Random.Range(0, titikSpawn.Length);
            Instantiate(ayamPrefab, titikSpawn[titikAcak].position, Quaternion.identity);
            
            // JEDA WAKTU: Menunggu 0.5 detik sebelum memunculkan ayam berikutnya
            yield return new WaitForSeconds(0.5f); 
        }
    }

    void NaikWave()
    {
        if (waveSaatIni < maksimalWave)
        {
            waveSaatIni += 1;
        }
        
        if (jumlahAyamPerWave < maksimalAyam)
        {
            jumlahAyamPerWave += 1; 
        }
    }

    void UpdateTeksUI()
    {
        if (teksWaveUI != null)
        {
            teksWaveUI.text = "WAVE " + waveSaatIni;
        }

        if (teksTimerUI != null)
        {
            if (waveSaatIni < maksimalWave)
            {
                teksTimerUI.text = "Next Wave: " + Mathf.Ceil(timerWave).ToString() + "s";
            }
            else
            {
                teksTimerUI.text = ""; 
            }
        }
    }
}