using DG.Tweening;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
public class Mousey : MonoBehaviour
{
    public GameObject pref_patineta,pref_vasos,pref_bicicleta,pref_metro,pref_pesca,pref_trole,pref_feria,
                      pref_monumento,pref_ascensor,pref_lancha;
    public GameObject go_menu, go_mapa, go_pref, go_activo, go_pausa, go_pausamapa, go_pausavisual, go_intro,go_opciones,go_final;
    public Transform t_mouse;
    public SpriteRenderer sr_mouse;
    public AudioClip auc_sfx;
    bool finalVisitado;
    void Start()
    {
        Cursor.visible=false;
    }
    void Update()
    {
        if(InputController.Instance.escape.WasPressedThisFrame() && GameManager.Instance.GetEstado()=="actividad")
        {
            GameManager.Instance.SetEstado("pausa");   GameManager.Instance.PausarAudio();   GameManager.Instance.SetEnPausa(true);  go_pausa.SetActive(true);
        }
        if(InputController.Instance.escape.WasPressedThisFrame() && GameManager.Instance.GetEstado()=="visual")
        {
            GameManager.Instance.SetEstado("pausa-visual");   GameManager.Instance.PausarAudio();   DOTween.PauseAll(); GameManager.Instance.SetEnPausa(true);  go_pausavisual.SetActive(true);
        }
        if(InputController.Instance.escape.WasPressedThisFrame() && GameManager.Instance.GetEstado()=="mapa")
        {
            GameManager.Instance.SetEstado("pausa-mapa");  GameManager.Instance.SetEnPausa(true);  go_pausamapa.SetActive(true);
        }
        if(InputController.Instance.escape.WasPressedThisFrame() && GameManager.Instance.GetEstado()=="pre")
        {
            GameManager.Instance.SetEstado("mapa");  go_pref=null;  Destroy(go_activo);  go_mapa.SetActive(true);
        }
        if(InputController.Instance.space.WasPressedThisFrame() && GameManager.Instance.GetEstado()=="intro")
        {
            GameManager.Instance.SetEstado("mapa");  GameManager.Instance.SetPrimeraVez(false);  go_intro.SetActive(false);  go_mapa.SetActive(true);
        }
        if(InputController.Instance.lClick.WasPressedThisFrame())
        {
            CheckFakeButtons();
        }
        MoveMouse();
    }
    void MoveMouse()
    {
        Vector3 mouseScreenPosition=Mouse.current.position.ReadValue();
        Vector3 mouseWorldPosition=Camera.main.ScreenToWorldPoint(new Vector2(mouseScreenPosition.x,mouseScreenPosition.y));
        t_mouse.position=new Vector3(mouseWorldPosition.x,mouseWorldPosition.y,0);
    }
    void CheckFakeButtons()
    {
        Ray ray=Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit2D hit=Physics2D.Raycast(ray.origin,ray.direction);
        Transform col=hit?hit.collider.transform:null;
        // Debug.Log(GameManager.Instance.GetEstado());
        // if(col!=null){Debug.Log(col.name);}else{Debug.Log("nada linda");}
        if(col && GameManager.Instance.GetEstado()=="menu")
        {
            if(col.name=="0")
            {   Intro();   }
            else
            if(col.name=="1")
            {  GameManager.Instance.SetEstado("opciones");   go_opciones.SetActive(true);   }
            else
            if(col.name=="2")
            {  Application.Quit();  }
        }else
        if(col && GameManager.Instance.GetEstado()=="mapa")
        {
            if(col.name=="act_patineta")
            {    GameManager.Instance.SetEstado("pre");  go_pref=pref_patineta;  go_activo=Instantiate(go_pref);  go_mapa.SetActive(false);  /*sr_mouse.enabled=false;*/  }else
            if(col.name=="act_vasos")
            {    GameManager.Instance.SetEstado("pre");  go_pref=pref_vasos;  go_activo=Instantiate(go_pref);  go_mapa.SetActive(false);  }else
            if(col.name=="act_bicicleta")
            {    GameManager.Instance.SetEstado("pre");  go_pref=pref_bicicleta;  go_activo=Instantiate(go_pref);  go_mapa.SetActive(false);  /*sr_mouse.enabled=false;*/  }else
            if(col.name=="act_metro")
            {    GameManager.Instance.SetEstado("pre");  go_pref=pref_metro;  go_activo=Instantiate(go_pref);  go_mapa.SetActive(false);  /*sr_mouse.enabled=false;*/  }else
            if(col.name=="act_pesca")
            {    GameManager.Instance.SetEstado("pre");  go_pref=pref_pesca;  go_activo=Instantiate(go_pref);  go_mapa.SetActive(false);  /*sr_mouse.enabled=false;*/  }else
            if(col.name=="act_trole")
            {    GameManager.Instance.SetEstado("pre");  go_pref=pref_trole;  go_activo=Instantiate(go_pref);  go_mapa.SetActive(false);  /*sr_mouse.enabled=false;*/  }else
            if(col.name=="act_feria")
            {    GameManager.Instance.SetEstado("pre");  go_pref=pref_feria;  go_activo=Instantiate(go_pref);  go_mapa.SetActive(false);  /*sr_mouse.enabled=false;*/  }else

            if(col.name=="pv_lancha" && GameManager.Instance.GetPescaDone() && GameManager.Instance.GetMetroDone())
            {    GameManager.Instance.SetEstado("visual");  go_pref=pref_lancha;  go_activo=Instantiate(go_pref);  go_mapa.SetActive(false);   }
            if(col.name=="pv_monumento" && GameManager.Instance.GetVasosDone() && GameManager.Instance.GetBicicletaDone())
            {    GameManager.Instance.SetEstado("visual");  go_pref=pref_monumento;  go_activo=Instantiate(go_pref);  go_mapa.SetActive(false);   }
            if(col.name=="pv_ascensor" && GameManager.Instance.GetPatinetaDone() && GameManager.Instance.GetBicicletaDone())
            {    GameManager.Instance.SetEstado("visual");  go_pref=pref_ascensor;  go_activo=Instantiate(go_pref);  go_mapa.SetActive(false);   }
        }else
        if(col && GameManager.Instance.GetEstado()=="actividad")
        {
            if(go_activo.name=="patineta(Clone)"){    }else //podría ser boton de pausa con mouse para todos? onda un else que tenga a todos
            if(go_activo.name=="vasos(Clone)"){   col.parent.parent.GetComponent<Vasos>().Resolver(col.name);   }else
            if(go_activo.name=="feria(Clone)"){   ScriptFeria(col.name,col.parent.parent.GetComponent<Feria>());   }
        }else
        if(col && GameManager.Instance.GetEstado()=="visual")
        {
            if(col.name=="0")
            {
                go_activo.GetComponent<PV>().go_texto.SetActive(false);
            }
        }else
        if(col && GameManager.Instance.GetEstado()=="pausa")
        {
            if(col.name=="0")
            {   GameManager.Instance.ResumirAudio();   //DOTween.
                GameManager.Instance.SetEstado("actividad");  go_pausa.SetActive(false);  GameManager.Instance.SetEnPausa(false);  }//sacardepausa
            else
            if(col.name=="1")
            {   GameManager.Instance.SetEstado("pre");  Destroy(go_activo);  go_activo=Instantiate(go_pref);  go_pausa.SetActive(false);  GameManager.Instance.SetEnPausa(false);  }//reiniciar
            else
            if(col.name=="2")
            {   GameManager.Instance.SetEstado("mapa");  go_mapa.SetActive(true);  Destroy(go_activo);  go_activo=null;  sr_mouse.enabled=true;  go_pausa.SetActive(false);  GameManager.Instance.SetEnPausa(false);   }//mapa
        }else
        if(col && GameManager.Instance.GetEstado()=="pausa-visual")
        {
            if(col.name=="0")
            {   GameManager.Instance.ResumirAudio();
                GameManager.Instance.SetEstado("visual");  go_pausavisual.SetActive(false);  GameManager.Instance.SetEnPausa(false);  }//sacardepausa
            else
            if(col.name=="1")
            {   GameManager.Instance.DetenerAudio();   CheckFinal();   }//mapa
        }else
        if(col && GameManager.Instance.GetEstado()=="pausa-mapa")
        {
            if(col.name=="0")
            {    GameManager.Instance.SetEstado("mapa");  go_pausamapa.SetActive(false);  GameManager.Instance.SetEnPausa(false);  }//mapa
            else
            if(col.name=="1")
            {    GameManager.Instance.SetEstado("menu");  go_pausamapa.SetActive(false);  GameManager.Instance.SetEnPausa(false);  go_menu.SetActive(true);  go_mapa.SetActive(false);  }//menu
        }else
        if(col && GameManager.Instance.GetEstado()=="opciones")
        {
            if(col.name=="0")
            {    if(GameManager.Instance.GetVolumen()>0){   GameManager.Instance.SetVolumen(-1);   }   ActualizarVol();   }else
            if(col.name=="1")
            {    if(GameManager.Instance.GetVolumen()<10){   GameManager.Instance.SetVolumen(1);   }   ActualizarVol();   }else
            if(col.name=="2")
            {    if(GameManager.Instance.GetSfx()>0){   GameManager.Instance.SetSfx(-1);   }   ActualizarVol();   GameManager.Instance.Reproducir(false,auc_sfx,1);   }else
            if(col.name=="3")
            {    if(GameManager.Instance.GetSfx()<10){   GameManager.Instance.SetSfx(1);   }   ActualizarVol();   GameManager.Instance.Reproducir(false,auc_sfx,1);   }
            if(col.name=="4")
            {    GameManager.Instance.SetEstado("menu");   go_opciones.SetActive(false);   }
        }else
        if(col && GameManager.Instance.GetEstado()=="final")
        {
            if(col.name=="0")
            {   GameManager.Instance.SetEstado("menu");  go_pausamapa.SetActive(false);  GameManager.Instance.SetEnPausa(false);  go_menu.SetActive(true);  go_final.SetActive(false);   }
            else
            if(col.name=="1")
            {   GameManager.Instance.SetEstado("mapa");  go_mapa.SetActive(true);   GameManager.Instance.SetEnPausa(false);   go_final.SetActive(false);   }
        }
    }
    async void Intro()
    {
        if(GameManager.Instance.GetPrimeraVez())
        {
            GameManager.Instance.SetEstado("intro");  go_menu.SetActive(false);  go_intro.SetActive(true);
            await GameManager.Instance.Esperar(2);
            go_intro.transform.GetChild(0).GetComponent<TextMeshPro>().DOColor(Color.white,.5f);
        }
        else
        {
            GameManager.Instance.SetEstado("mapa");  go_menu.SetActive(false);  go_mapa.SetActive(true);
        }
    }
    void CheckFinal()
    {
        Destroy(go_activo);   go_activo=null;
        go_pausavisual.SetActive(false);
        if(GameManager.Instance.GetAscensorDone() && GameManager.Instance.GetMonumentoDone() && GameManager.Instance.GetLanchaDone() && !finalVisitado)
        {   finalVisitado=true;   GameManager.Instance.SetEstado("final");   go_final.SetActive(true);   }
        else
        {
            GameManager.Instance.SetEstado("mapa");   go_mapa.SetActive(true);  
            GameManager.Instance.SetEnPausa(false);
        }
    }
    public SpriteRenderer[] sr_vol,sr_sfx;
    public AudioSource aus_musica,aus_sfx;
    void ActualizarVol()
    {
        for(int i=0; i<10; i++)
        {
            if(GameManager.Instance.GetVolumen()>i){   sr_vol[i].DOFade(1,0);   }else{   sr_vol[i].DOFade(0,0);   }
            if(GameManager.Instance.GetSfx()>i){   sr_sfx[i].DOFade(1,0);   }else{   sr_sfx[i].DOFade(0,0);   }
        }
        Debug.Log(GameManager.Instance.GetVolumen());
        aus_musica.volume=GameManager.Instance.GetVolumen()/10f;
        aus_sfx.volume=GameManager.Instance.GetSfx()/10f;
    }
    void ScriptFeria(string name, Feria x)
    {
        if(name=="0"){   x.FrutaNueva(0);   }else
        if(name=="1"){   x.FrutaNueva(1);   }else
        if(name=="2"){   x.FrutaNueva(2);   }else
        if(name=="3"){   x.Confirmar();   }
    }
}
