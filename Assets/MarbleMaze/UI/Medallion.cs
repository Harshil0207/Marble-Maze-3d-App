using UnityEngine;
using UnityEngine.UI;
namespace MM {
 // Mesh drawn directly into the canvas. No extra font glyphs or icon textures.
 public sealed class Medallion:MaskableGraphic {
    public bool logo,earned;
    public int index;
    public bool animate;
    float start;
    protected override void OnEnable(){base.OnEnable();start=Time.unscaledTime;raycastTarget=false;}
    void Update(){
      if(!animate)return;
      if(logo||Time.unscaledTime-start<.85f)SetVerticesDirty();
      else{animate=false;SetVerticesDirty();}
    }
    protected override void OnPopulateMesh(VertexHelper vh){
       vh.Clear();var rect=rectTransform.rect;
       float r=Mathf.Min(rect.width,rect.height)*.48f,t=Time.unscaledTime-start;
       Vector2 Center(float angle,float radius)=>new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius;
       void Point(Vector2 v,Color shade)=>vh.AddVert(rect.center+r*v,shade,Vector2.zero);
       Color light=new Color(1,.92f,.59f),amber=new Color(.79f,.44f,.13f);
       if(!logo){
          float scale=animate?Mathf.SmoothStep(.15f,1,Mathf.Clamp01((t-.12f*index)*6)):1;
          Color grey=new Color(.35f,.24f,.17f);Point(Vector2.zero,earned?light:grey);
          for(int i=0;i<10;i++)Point(Center(Mathf.PI*(.5f+.2f*i),scale*(i%2==0?1:.48f)),earned?(i%2==0?light:amber):grey);
          for(int i=0;i<10;i++)vh.AddTriangle(0,(i+1)%10+1,i+1);return;
       }
       for(int ring=0;ring<3;ring++){
          float radius=1-ring*.29f;
          for(int j=0;j<=64;j++){
             float angle=ring*2.5f+j*.083f;
             int k=vh.currentVertCount;
             Point(Center(angle,radius),light);Point(Center(angle,radius-.095f),amber);
             if(j>0){vh.AddTriangle(k-2,k-1,k);vh.AddTriangle(k-1,k+1,k);}
          }
       }
       var center=Center(animate?t*3:2,.55f);int ball=vh.currentVertCount;
       Point(center+new Vector2(-.05f,.04f),Color.white);
       for(int i=0;i<32;i++)Point(center+Center(i*Mathf.PI/16,.13f),new Color(.29f,.34f,.4f));
       for(int i=0;i<32;i++)vh.AddTriangle(ball,ball+1+(i+1)%32,ball+1+i);
    }
 }
}
