using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.Assets
{
  public class AssetItem 
  {
    protected string      m_Desc = "New Item";
    protected AssetType   m_Type = AssetType.UNKNOWN;
    public System.Windows.Forms.TreeNode   m_Node = null;
    public AssetProject   m_Project = null;

    public string Name
    {
      get
      {
        return m_Desc;
      }
      set
      {
        m_Desc = value;
      }
    }

    public AssetType Type
    {
      get
      {
        return m_Type;
      }
    }

    public virtual void Display( Xtreme.XMRenderer Renderer )
    {
    }

    public virtual bool LoadResource( Xtreme.XMRenderer Renderer )
    {
      return true;
    }

    public virtual bool UnloadResource( Xtreme.XMRenderer Renderer )
    {
      return true;
    }

    public bool ReloadResource( Xtreme.XMRenderer Renderer )
    {
      UnloadResource( Renderer );
      return LoadResource( Renderer );
    }

    public void Invalidate()
    {
      m_Project.PanelView.Invalidate();
    }

    public virtual bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      return true;
    }

    public virtual GR.Strings.XMLElement ToXML()
    {
      return null;
    }
  }
}
