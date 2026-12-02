using UnityEngine;
using Cysharp.Threading.Tasks;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    void Awake(){  if(Instance==null){  Instance=this;  DontDestroyOnLoad(gameObject);  }else{  Destroy(gameObject);  return;  }  }

    bool patineta_done;
    public bool GetPatinetaDone(){  return patineta_done;  } 
    public void SetPatinetaDone(bool x){  patineta_done=x;  if(x){  sr_patineta.color=c_green;  CheckCompletos();  }  }

    bool vasos_done;
    public bool GetVasosDone(){  return vasos_done;  } 
    public void SetVasosDone(bool x){  vasos_done=x;  if(x){  sr_vasos.color=c_green;  CheckCompletos();  }  }

    bool bicicleta_done;
    public bool GetBicicletaDone(){  return bicicleta_done;  } 
    public void SetBicicletaDone(bool x){  bicicleta_done=x;  if(x){  sr_bicicleta.color=c_green;  CheckCompletos();  }  }
    
    bool metro_done;
    public bool GetMetroDone(){  return metro_done;  } 
    public void SetMetroDone(bool x){  metro_done=x;  if(x){  sr_metro.color=c_green;  CheckCompletos();  }  }

    bool pesca_done;
    public bool GetPescaDone(){  return pesca_done;  } 
    public void SetPescaDone(bool x){  pesca_done=x;  if(x){  sr_pesca.color=c_green;  CheckCompletos();  }  }

    bool trole_done;
    public bool GetTroleDone(){  return trole_done;  } 
    public void SetTroleDone(bool x){  trole_done=x;  if(x){  sr_trole.color=c_green;  CheckCompletos();  }  }

    bool feria_done;
    public bool GetFeriaDone(){  return feria_done;  } 
    public void SetFeriaDone(bool x){  feria_done=x;  if(x){  sr_feria.color=c_green;  CheckCompletos();  }  }

    bool monumento_done;
    public bool GetMonumentoDone(){  return monumento_done;  } 
    public void SetMonumentoDone(bool x){  monumento_done=x;  if(x){  sr_pvMonumento.color=c_green;  }  }

    bool ascensor_done;
    public bool GetAscensorDone(){  return ascensor_done;  } 
    public void SetAscensorDone(bool x){  ascensor_done=x;  if(x){  sr_pvAscensor.color=c_green;  }  }

    bool lancha_done;
    public bool GetLanchaDone(){  return lancha_done;  } 
    public void SetLanchaDone(bool x){  lancha_done=x;  if(x){  sr_pvLancha.color=c_green;  }  }

    public bool en_pausa;
    public bool GetEnPausa(){  return en_pausa;  }
    public void SetEnPausa(bool x){  en_pausa=x;  }

    bool primeravez=true;
    public bool GetPrimeraVez(){  return primeravez;  }
    public void SetPrimeraVez(bool x){  primeravez=x;  }

    int volumen=5;
    public int GetVolumen(){   return volumen;   }
    public void SetVolumen(int x){   volumen+=x;   }
    int sfx=5;
    public int GetSfx(){   return sfx;   }
    public void SetSfx(int x){   sfx+=x;   }

    void CheckCompletos()
    {
        if(!lancha_done && metro_done && pesca_done){  sr_pvLancha.color=c_yellow;  }
        if(!monumento_done && vasos_done && trole_done && feria_done){  sr_pvMonumento.color=c_yellow;  }
        if(!ascensor_done && patineta_done && bicicleta_done && feria_done){  sr_pvAscensor.color=c_yellow;  }
    }
    public void Reproducir(bool loop,AudioClip clip,int mOe)
    {
        aus_mOe[mOe].clip=clip;
        aus_mOe[mOe].Play();
        aus_mOe[mOe].loop=loop;
    }
    public void Reproducir(bool loop,AudioClip clip,int mOe,float speed)
    {
        aus_mOe[mOe].clip=clip;
        aus_mOe[mOe].Play();
        aus_mOe[mOe].loop=loop;
        aus_mOe[mOe].pitch=speed;
    }
    public void DetenerAudio()
    {
        aus_mOe[0].Stop();   aus_mOe[1].Stop();
        aus_mOe[0].clip=null;   aus_mOe[1].clip=null;
        aus_mOe[0].loop=false;   aus_mOe[1].loop=false;
    }
    public void PausarAudio()
    {   aus_mOe[0].pitch=0;   aus_mOe[1].pitch=0;   }
    public void ResumirAudio()
    {   aus_mOe[0].pitch=1;   aus_mOe[1].pitch=1;   }

    [SerializeField]
    private string estado="menu";
    public string GetEstado(){  return estado;  } 
    public void SetEstado(string x){  estado=x;  }
    public Color c_red,c_yellow,c_green;
    public SpriteRenderer sr_patineta,sr_vasos,sr_bicicleta,sr_metro,sr_pesca,sr_trole,sr_feria,
                          sr_pvMonumento,sr_pvAscensor,sr_pvLancha;
    public AudioSource[] aus_mOe;
    public async UniTask Esperar(float segundos)
    {
        float tiempoRestante=segundos;  while (tiempoRestante>0)
        {  if(en_pausa){  await UniTask.Yield();  continue;  }  tiempoRestante -= Time.deltaTime;  await UniTask.Yield();  }
    }
}