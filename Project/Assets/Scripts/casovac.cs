using UnityEngine;
using TMPro; // Odkomentuj, pokud budeš chtít čas vypisovat do TextMeshPro UI

public class casovac : MonoBehaviour
{
    [Header("Nastavení času")]
    [Tooltip("Počáteční čas v sekundách")]
    public float vychoziCas = 60f;
    private float zbyvajiciCas;
    private bool casBezi = false;

    [Header("Odkazy na objekty")]
    [Tooltip("Objekt hráče, který se má přesunout")]
    public Transform hrac;
    [Tooltip("Prázdný GameObject označující start prvního levelu")]
    public Transform startPrvnihoLevelu;

    public TextMeshProUGUI textCasovace;

    void Start()
    {
        ResetujCasovac();
        SpustCasovac();
    }

    void Update()
    {
        if (!casBezi) return;

        if (zbyvajiciCas > 0)
        {
            zbyvajiciCas -= Time.deltaTime;
            AktualizujUI();
        }
        else
        {
            zbyvajiciCas = 0;
            casBezi = false;
            AktualizujUI();
            CasVyprsel();
        }
    }

    void CasVyprsel()
    {
        Debug.Log("Čas vypršel! Vracím hráče na začátek 1. levelu.");

        if (hrac != null && startPrvnihoLevelu != null)
        {
            // Pokud používáš CharacterController, je nutné ho před změnou pozice na moment vypnout
            CharacterController cc = hrac.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            // Přesun hráče na startovní pozici
            hrac.position = startPrvnihoLevelu.position;

            // Vynulování rychlosti, pokud hráč používá Rigidbody (2D nebo 3D)
            Rigidbody rb = hrac.GetComponent<Rigidbody>();
            if (rb != null) rb.linearVelocity = Vector3.zero;

            Rigidbody2D rb2d = hrac.GetComponent<Rigidbody2D>();
            if (rb2d != null) rb2d.linearVelocity = Vector2.zero;

            if (cc != null) cc.enabled = true;
        }
        else
        {
            Debug.LogWarning("Chybí přiřazený Hráč nebo Start prvního levelu v Inspektoru!");
        }

        // Znovu spustí odpočet pro další pokus
        ResetujCasovac();
        SpustCasovac();
    }

    public void SpustCasovac()
    {
        casBezi = true;
    }

    public void PozastavCasovac()
    {
        casBezi = false;
    }

    public void ResetujCasovac()
    {
        zbyvajiciCas = vychoziCas;
        AktualizujUI();
    }

    void AktualizujUI()
    {
        // Zde můžeš formátovat čas do UI (např. minuty:sekundy)

        if (textCasovace != null)
        {
            int minuty = Mathf.FloorToInt(zbyvajiciCas / 60);
            int sekundy = Mathf.FloorToInt(zbyvajiciCas % 60);
            textCasovace.text = string.Format("{0:00}:{1:00}", minuty, sekundy);
        }

    }
}
