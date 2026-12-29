using UnityEngine;
namespace MM {
// An elevated staging lane ends above the main board's verified spawn.
// Its square shaft confines a free-falling ball until it clears the rails.
public sealed class DropLane{
  readonly Transform model,physics;
  public readonly Vector3 entrance,landing;
  public bool active=true;
  public DropLane(BoardMeshBuilder board){
    landing=board.map.nodes[board.map.start];
    var axis=-landing.normalized;
    entrance=landing+axis*.117f+Vector3.up*.084f;
    var rot=Quaternion.LookRotation(axis);
    model=new GameObject("Upper gallery").transform;model.SetParent(board.visual,false);
    physics=new GameObject("Chute").transform;physics.SetParent(board.solid,false);
    void Block(float x,float y,float z,float width,float h,float length,Material mat){
       var p=landing+rot*new Vector3(x,y,z);
       var size=new Vector3(width,h,length);
       var go=board.Piece(PrimitiveType.Cube,p,size,mat,"Drop lane");
       go.transform.SetParent(model,false);go.transform.localRotation=rot;
       var wall=board.Box(p,size,"Drop lane");wall.transform.SetParent(physics,false);wall.transform.localRotation=rot;
    }
    var c=board.cfg;
    Block(0,.08f,.086f,.046f,.008f,.126f,c.surfaces[8]);
    foreach(float sign in new[]{-1f,1f}){
       Block(sign*.026f,.095f,.086f,.006f,.032f,.126f,c.brass);
       Block(sign*.026f,.072f,0,.006f,.078f,.046f,c.cyan);
    }
    Block(0,.072f,-.026f,.058f,.078f,.006f,c.cyan);
    Block(0,.095f,.15f,.058f,.032f,.006f,c.brass);
    Block(0,.055f,.026f,.046f,.044f,.006f,c.cyan);
    for(int i=0;i<4;i++){
       var dot=board.Disc(landing+axis*(.032f+i*.016f)+Vector3.up*.0844f,.003f,.0008f,c.cyan);
       dot.transform.SetParent(model,false);
    }
  }
  public void Land(){
    active=false;physics.gameObject.SetActive(false);model.gameObject.SetActive(false);
  }
}
}
