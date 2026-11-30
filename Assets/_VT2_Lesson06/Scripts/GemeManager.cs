using UnityEngine;
using UnityEngine.InputSystem;

public class GemeManager : MonoBehaviour
{
    public GameStage Stage01;
    public Player player01;
    void Start()
    {
        //ステージのクラスをインスタンス化
        Stage01 = new GameStage("GameStage");
        Stage01.CreateShape();

        player01 = new Player("Player01");
        player01.CreateShape();
    }
    void Update()
    {
            Stage01.Update();
            player01.Update();
    }

    private void OnDestroy()
    {
        Stage01 = null;
        player01 = null;
    }
}
