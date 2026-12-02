using DG.Tweening;
using TMPro;
using UnityEngine;
public class Metro : MonoBehaviour
{
    public Transform t_barraEnergia;
    bool terminado,doneBefore;
    float timer=20;
    public GameObject go_final,go_perdiste;
    int etapa=0,actual=0;
    public Transform[] t_etapas;
    public int[] inputs;
    public Sprite[] spr_inputs;
    SpriteRenderer[] sr_inputs=new SpriteRenderer[4];
    public Transform t_val;
    public SpriteRenderer sr_fondo;
    public Sprite[] spr_fondo;
    public AudioClip auc_metro;
    void Start()
    {
        // if(GameManager.Instance.GetMetroDone()){   doneBefore=true;   }

        RandomInputs();
        GameManager.Instance.Reproducir(false,auc_metro,1);
    }
    void Update()
    {   Tiempo();   }
    void Tiempo()
    {
        if(timer>0 && !terminado && !GameManager.Instance.GetEnPausa() && etapa!=3)
        {   timer-=Time.deltaTime;  t_barraEnergia.localScale=new Vector2(timer/20,1);   Inputs();   }else
        if(timer<=0 && !terminado)
        {   Lost();   }else
        if(etapa==3 && !terminado)
        {   Won();   }
    }
    void Inputs()
    {
        if(InputController.Instance.w.WasPressedThisFrame())
        {   if(inputs[actual]==0){   sr_inputs[actual].sprite=null;   actual++;   }
            else{   Lost();   }   }else
        if(InputController.Instance.a.WasPressedThisFrame())
        {   if(inputs[actual]==1){   sr_inputs[actual].sprite=null;   actual++;   }
            else{   Lost();   }   }else
        if(InputController.Instance.s.WasPressedThisFrame())
        {   if(inputs[actual]==2){   sr_inputs[actual].sprite=null;   actual++;   }
            else{   Lost();   }   }else
        if(InputController.Instance.d.WasPressedThisFrame())
        {   if(inputs[actual]==3){   sr_inputs[actual].sprite=null;   actual++;   }
            else{   Lost();   }   }

        if(actual==4){   etapa++;   CambioEtapa();   actual=0;   }
    }
    void RandomInputs()
    {
        if(etapa==4){   return;   }
        inputs=new int[]{   Random.Range(0,4),Random.Range(0,4),Random.Range(0,4),Random.Range(0,4)   };
        for(int i=0;i<4;i++)
        {
            sr_inputs[i]=t_etapas[etapa].GetChild(i).GetComponent<SpriteRenderer>();
            sr_inputs[i].sprite=spr_inputs[inputs[i]];
            sr_inputs[i].enabled=true;
        }
    }
    void CambioEtapa()
    {   if(etapa==3){   return;   }   sr_fondo.sprite=spr_fondo[etapa-1];   t_val.DOMove(t_etapas[etapa].GetChild(4).position,.3f);   RandomInputs();   }
    void Won()
    {
        DOTween.KillAll();
        GameManager.Instance.DetenerAudio();
        terminado=true;
        go_final.SetActive(true);
        GameManager.Instance.SetEstado("pausa");
        if(!doneBefore){   GameManager.Instance.SetMetroDone(true);   }
    }
    void Lost()
    {
        DOTween.KillAll();
        GameManager.Instance.DetenerAudio();
        terminado=true;
        go_perdiste.SetActive(true);
        GameManager.Instance.SetEstado("pausa");
    }
}
