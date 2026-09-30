using UnityEngine;

public class Ability : MonoBehaviour
{
    public int level;

    public virtual void Execute()
    {

    }

    public virtual void LevelUp()
    {
        level++;


    }

}
