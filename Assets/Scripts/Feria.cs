using UnityEngine;
using DG.Tweening;
using TMPro;
public class Feria : MonoBehaviour
{
    public Transform[] t_posiciones,t_fruta_spawn;
    int pos_actual;
    int[] pedido=new int[3],entrega=new int[3];
    public GameObject[] pref_fruta;
    public Transform t_bolsa,t_cliente;
    bool terminado,doneBefore;
    public GameObject go_final,go_perdiste;
    public SpriteRenderer[] sr_pedido;
    public Sprite[] spr_fruta;
    public TextMeshPro[] txt_pedido;
    public SpriteRenderer sr_verde,sr_rojo;
    public AudioClip auc_pesa;
    int vidas=3,clientes;
    public GameObject[] go_vidas;
    public TextMeshPro txt_clientes;
    void Start()
    {
        clientes=Random.Range(5,5);   txt_clientes.text="x "+clientes;
        PedidoNuevo();
    }
    void Update()
    {
        if(InputController.Instance.tab.WasPressedThisFrame() && !terminado)
        {   terminado=true;   Won();   }
    }
    public void FrutaNueva(int cual)
    {
        if(pos_actual==10){   return;  }
        GameObject n=Instantiate(pref_fruta[cual],t_fruta_spawn[cual]);
        n.transform.DOMove(t_posiciones[pos_actual].position,.4f);
        n.transform.parent=t_bolsa;
        if(cual==0){   entrega[0]++;   }else if(cual==1){   entrega[1]++;   }else if(cual==2){   entrega[2]++;   }

        GameManager.Instance.Reproducir(false,auc_pesa,1);

        pos_actual++;
    }
    public void Confirmar()
    {
        if(entrega[0]==pedido[0] && entrega[1]==pedido[1] && entrega[2]==pedido[2])
        {
            Entregar();
            pedido=new int[3];   entrega=new int[3];
            sr_rojo.DOFade(0,0);  sr_verde.DOFade(.4f,.2f).OnComplete(()=>{sr_verde.DOFade(0,.075f);});
            PedidoNuevo();
        }else
        {
            Devolver();
            entrega=new int[3];
            sr_verde.DOFade(0,0);  sr_rojo.DOFade(.4f,.2f).OnComplete(()=>{sr_rojo.DOFade(0,.075f);});
        }
        pos_actual=0;
    }
    void Entregar()
    {
        for(int i=t_bolsa.childCount;i>0;i--)
        {
            Transform x=t_bolsa.GetChild(i-1);
            x.DOMove(t_cliente.position,.3f).OnComplete(()=>Destroy(x.gameObject));
        }
        clientes--;   txt_clientes.text="x "+clientes;
        if(clientes==0){   Won();   }
    }
    void Devolver()
    {
        for(int i=t_bolsa.childCount;i>0;i--)
        {
            Transform x=t_bolsa.GetChild(i-1);
            if(x.name=="pref_manzana(Clone)")
            {   x.DOMove(t_fruta_spawn[0].position,.3f).OnComplete(()=>Destroy(x.gameObject));   }else
            if(x.name=="pref_naranja(Clone)")
            {   x.DOMove(t_fruta_spawn[1].position,.3f).OnComplete(()=>Destroy(x.gameObject));   }else
            if(x.name=="pref_frutilla(Clone)")
            {  x.DOMove(t_fruta_spawn[2].position,.3f).OnComplete(()=>Destroy(x.gameObject));   }
        }
        vidas--;
        if(vidas==2){go_vidas[2].SetActive(false);}else
        if(vidas==1){go_vidas[1].SetActive(false);}else
        if(vidas==0){   Lost();   }
    }
    void PedidoNuevo()
    {
        int primera=Random.Range(0,3);
        int cantidad=Random.Range(1,10);
        int segunda=-1,cantidad2=-1;
        
        sr_pedido[0].sprite=spr_fruta[primera];
        txt_pedido[0].text="x"+cantidad;
        pedido[primera]=cantidad;
        
        if(cantidad<10)
        {
            cantidad2=Random.Range(0,10-cantidad);
            if(cantidad2>0)
            {
                segunda=primera;
                while(segunda==primera){   segunda=Random.Range(0,3);   }
                sr_pedido[1].sprite=spr_fruta[segunda];
                txt_pedido[1].text="x"+cantidad2;
                pedido[segunda]=cantidad2;
            }else
            {
                sr_pedido[1].sprite=null;
                txt_pedido[1].text="";
            }
        }else
        {
            sr_pedido[1].sprite=null;
            txt_pedido[1].text="";
        }
    }
    void Won()
    {
        DOTween.KillAll();
        GameManager.Instance.DetenerAudio();
        terminado=true;
        go_final.SetActive(true);
        GameManager.Instance.SetEstado("pausa");
        if(!doneBefore){   GameManager.Instance.SetFeriaDone(true);   }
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
