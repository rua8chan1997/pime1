using UnityEngine;
using Game.Manager.ItemStorage.ItemDynamic;
 


public class DataVisualizeManager : SingletonDontDestroy<DataVisualizeManager>
{

    public TestDynamicItemData testDynamicItemData;

    protected override void Awake()
    {
        base.Awake();
    }
}