using UnityEngine;
public class PV : MonoBehaviour
{
    public GameObject go_presente,go_futuro;
    public string cual;
    bool primeravez=true;
    public AudioClip auc_pv;
    public GameObject go_texto;
    void Update()
    {
        if(InputController.Instance.tab.WasPressedThisFrame())
        {
            if(go_presente.activeSelf)
            {   go_presente.SetActive(false);   go_futuro.SetActive(true);   CheckFirst(cual);   }else
            {   go_presente.SetActive(true);   go_futuro.SetActive(false);   }
        }
    }
    void Start()
    {
        if(cual=="monumento")
        {   GameManager.Instance.Reproducir(true,auc_pv,0);   }else
        if(cual=="lancha")
        {   GameManager.Instance.Reproducir(true,auc_pv,0);   }
    }
    void CheckFirst(string x)
    {
        if(!primeravez){   return;   }
        primeravez=false;
        if(x=="ascensor")
        {   GameManager.Instance.SetAscensorDone(true);   }else
        if(x=="monumento")
        {   GameManager.Instance.SetMonumentoDone(true);   }else
        if(x=="lancha")
        {   GameManager.Instance.SetLanchaDone(true);   }
        Texto();
    }
    void Texto()
    {
        go_texto.SetActive(true);
    }
}
