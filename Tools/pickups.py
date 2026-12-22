import bpy as b,struct,os
from math import sin,cos,pi
b.ops.wm.read_factory_settings(use_empty=True)
f=open('Assets/Resources/Pickups.bytes','wb')
mats={}
dark='13223B'; white='EDFFFF'; cyan='28F6FF'; orange='FF5721'; gold='FFC437'; blue='3384FF'; pink='FF52DA'; silver='95ABCD'
def add(o,c,bev=0):
 if c not in mats:
  m=b.data.materials.new(c)
  m.diffuse_color=(*[(v/255)**2.2 for v in bytes.fromhex(c)],1);mats[c]=m
 o.data.materials.append(mats[c])
 if bev:
  mod=o.modifiers.new('Edge','BEVEL');mod.width=bev;mod.segments=1
 parts.append(o)
def prism(pts,y,h,c,bev=.02):
 verts=[(x,y+dy,z) for dy in (-h/2,h/2) for x,z in pts]
 n=len(pts);faces=[list(range(n)),list(reversed(range(n,n*2)))]
 for k in range(n):faces.append((k,k+n,(k+1)%n+n,(k+1)%n))
 mesh=b.data.meshes.new('Prism');mesh.from_pydata(verts,[],faces);o=b.data.objects.new('Prism',mesh);b.context.collection.objects.link(o);add(o,c,bev)
def bar(x,z,w,h,y,c,dep=.09):
 prism([(x-w/2,z-h/2),(x+w/2,z-h/2),(x+w/2,z+h/2),(x-w/2,z+h/2)],y,dep,c,.012)
def disk(x,y,z,r,r2,h,c,front=False,n=14):
 b.ops.mesh.primitive_cone_add(vertices=n,radius1=r,radius2=r2,depth=h,location=(x,y,z),rotation=(pi/2 if front else 0,0,0))
 add(b.context.object,c)
def scaled(p,k):return [(x*k,z*k) for x,z in p]
for idx,label in enumerate(['Nitro','Mermi','Kalkan','Kredi','Tampon']):
 parts=[]
 if idx==0:
  for dz in [-.39,.34]:
   pts=[(-.94,dz-.51),(0,dz+.05),(.94,dz-.51),(.94,dz+.02),(0,dz+.59),(-.94,dz+.02)]
   prism(pts,0,.34,'0073A7',.045)
   prism([(x*.94,z+.034) for x,z in pts],-.18,.09,cyan)
   prism([(-.76,dz-.28),(0,dz+.17),(.76,dz-.28),(.76,dz-.12),(0,dz+.34),(-.76,dz-.12)],-.24,.05,white,.01)
 elif idx==1:
  for i in [-1,0,1]:
   x=i*.55;z=-abs(i)*.23
   for a,r,r2,h,c in [(-.65,.272,.272,.12,gold),(-.55,.222,.222,.08,dark),(-.15,.25,.25,.72,'F28F22'),(.22,.25,.189,.08,gold),(.34,.186,.173,.16,'FF521B'),(.55,.173,.115,.26,orange),(.77,.115,.012,.18,'FFBA68')]:
    disk(x,0,z+a,r,r2,h,c)
   bar(x-.09,z-.13,.06,.58,-.24,'FFE58C',.035)
  bar(0,-.48,1.64,.2,-.26,dark);bar(0,-.48,1.48,.075,-.32,orange)
 elif idx==2:
  pts=[(0,-1),(.63,-.52),(.89,.04),(.89,.76),(0,1),(-.89,.76),(-.89,.04),(-.63,-.52)]
  for k,y,c in [(1,0,'174ECC'),(.92,-.14,white),(.81,-.24,blue),(.68,-.32,'163697')]:prism(scaled(pts,k),y,.17,c,.036)
  prism([(0,-.6),(.41,-.15),(.48,.37),(0,.53)],-.425,.08,'33BAFF')
  prism([(-.48,.37),(-.41,-.15),(0,-.6),(0,.53)],-.425,.08,white)
 elif idx==3:
  for y,r,h,c in [(0,.94,.36,'C87618'),(-.19,.92,.09,'FFDF55'),(-.245,.785,.06,'B96015'),(-.28,.72,.06,gold)]:disk(0,y,0,r,r,h,c,True,20)
  for i in range(16):
   a=i*pi/8;disk(.85*cos(a),-.248,.85*sin(a),.029,.029,.03,white,True,6)
  pts=[(.42,.26),(.25,.43),(-.23,.43),(-.42,.23),(-.42,-.23),(-.23,-.43),(.25,-.43),(.42,-.26),(.26,-.13),(.15,-.22),(-.12,-.22),(-.19,-.15),(-.19,.15),(-.12,.22),(.15,.22),(.26,.13)]
  bar(0,0,.125,1.09,-.345,'96430C');prism(pts,-.42,.12,'96430C');prism(pts,-.492,.052,white,.012)
 else:
  disk(0,0,.03,.16,.16,1.45,silver)
  for sign in [-1,1]:
   disk(0,0,.68*sign,.52,.52,.13,dark);disk(0,0,.76*sign,.52,.52,.08,pink)
   disk(0,0,.86*sign,.28,.28,.15,silver)
   prism([(sign*x,z) for x,z in [(.59,-.49),(.88,-.69),(.88,.69),(.59,.49)]],0,.32,'9124C9')
   bar(.77*sign,0,.115,.85,-.17,pink)
  curve=b.data.curves.new('Spring','CURVE');curve.dimensions='3D';curve.bevel_depth=.095;curve.bevel_resolution=1
  path=curve.splines.new('POLY');path.points.add(80)
  for i,p in enumerate(path.points):p.co=(.4*cos(i*pi/10),.4*sin(i*pi/10),-.63+i*.01575,1)
  o=b.data.objects.new('Spring',curve);b.context.collection.objects.link(o);add(o,'FF62EC')
 b.context.view_layer.update();dg=b.context.evaluated_depsgraph_get()
 triangles=[]
 for o in parts:
  ev=o.evaluated_get(dg);mesh=ev.to_mesh();mesh.calc_loop_triangles()
  for tri in mesh.loop_triangles:
   for k in reversed(tri.vertices):
    x,y,z=ev.matrix_world@mesh.vertices[k].co
    triangles.append(struct.pack('<fffBBB',x,z,y,*bytes.fromhex(mesh.materials[0].name)))
  ev.to_mesh_clear()
 f.write(struct.pack('<i',len(triangles)));f.writelines(triangles)
 root=b.data.objects.new(label,None);b.context.collection.objects.link(root)
 for o in parts:o.parent=root
 root.location.x=(idx-2)*2.6
 print(label,len(triangles)//3)
f.close()
b.ops.wm.save_as_mainfile(filepath=os.path.abspath('Tools/Pickups.blend'))

