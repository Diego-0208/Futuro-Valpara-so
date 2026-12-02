using DG.Tweening;
using TMPro;
using UnityEngine;
public class Ascensor : MonoBehaviour
{
    bool canSwitch,switched,doneBefore;
    float limite=20f;
    bool up;
    public Transform t_bg;
    float duracion=10f,espera=3f;
    public GameObject go_presente,go_futuro;
    void Start()
    {
        Mover();
    }
    void Mover()
    {
        t_bg.DOLocalMoveY(limite*(up?1:-1),duracion).OnComplete(()=>Esperar());
    }
    async void Esperar()
    {
        await GameManager.Instance.Esperar(espera);
        up=!up;
        Mover();
    }
}
