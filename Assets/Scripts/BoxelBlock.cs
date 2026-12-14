using UnityEngine;

public class BoxelBlock :MonoBehaviour
{
    public int _blockType ;

    public void SetBlockType(int _blockType)
    {
        this._blockType = _blockType;
    }

    public void SetBlockMaterial()
    {
        Material mat = GetComponent<Renderer>().material;
        switch (_blockType)
        {
            case 0:
                mat.color = Color.white;
                break;
            case 1:
                mat.color = Color.saddleBrown;
                break;
            case 2:
                mat.color = Color.gray;
                break;
        }
    }

}
