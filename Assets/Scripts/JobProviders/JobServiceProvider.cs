using UnityEngine;

public abstract class JobSelection : ServiceProviderSO<IJobSelectionService>
{
  public Texture2D icon;

  public override abstract IJobSelectionService CreateTypedService();

  public Texture2D GetIcon()
  {
    return icon;
  }

}