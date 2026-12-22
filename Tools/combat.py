import bpy as b,math,struct,colorsys,os
b.ops.wm.read_factory_settings(use_empty=True)
f=open('Assets/Resources/Fleet.bytes','wb')
forms='AWQXCVTYHNMIOL'
for i in range(32):
 kind=forms[i%14];edition=i//14
 a=i%5; d=i//5; kit=(i*5+i//8)%8; stripe=2 if i%3==0 else 3
 palette=[colorsys.hsv_to_rgb((.035+i*.382)%1,.82,1),(.045,.055,.09),(.96,.98,1),(.05,.86,1),(.21,.26,.33),(1,.22,.04)]
 palette[3]=colorsys.hsv_to_rgb([.51,.12,.53,.87,.06,.39,.57,.94][kit],.78,1)
 if kit in (1,5):palette[4]=(.09,.19,.25)
 mats=[]
 for j,c in enumerate(palette):
  m=b.data.materials.new(str(i)+'_'+str(j));m.diffuse_color=(*[v**2.2 for v in c],1);mats.append(m)
 parts=[]
 def part(x,y,z,w,l,h,k,n=0,r=0):
  if n:b.ops.mesh.primitive_cylinder_add(vertices=n,radius=.5,depth=1,rotation=(0,math.pi/2,0))
  else:b.ops.mesh.primitive_cube_add(size=1)
  o=b.context.object;o.location=(x,y,z);o.scale=(l,h,w) if n else (w,l,h);o.data.materials.append(mats[k])
  b.ops.object.transform_apply(location=False,rotation=True,scale=True)
  o.rotation_euler.x=r
  if not n:
   mod=o.modifiers.new('Edge','BEVEL');mod.width=min(.14,min(w,l,h)*.24);mod.segments=1;b.ops.object.modifier_apply(modifier=mod.name)
  parts.append(o)
 def shell(sections,k):
  vs=[];fs=[]
  for j,(x,y,z,w,h) in enumerate(sections):
   for u,v in [(-1,0),(-.64,.85),(.64,.85),(1,0),(.63,-1),(-.63,-1)]:vs.append((x+w*u,y,z+h*v))
   if j:
    for m in range(6):
     l=6*j+m;q=6*j+(m+1)%6;fs.append((l-6,l,q,q-6))
  fs.extend([tuple(reversed(range(6))),tuple(range(len(vs)-6,len(vs)))])
  mesh=b.data.meshes.new('Aero');mesh.from_pydata(vs,[],fs);o=b.data.objects.new('Aero',mesh);b.context.collection.objects.link(o);mesh.materials.append(mats[k]);parts.append(o)
 # span stations of the paired side fairings: x, longitudinal position, half-width, altitude
 profiles=[
 [(1.48,-2,.29,.57),(1.26,-.91,.43,.69),(.93,.2,.32,.55),(.18,2.25,.09,.37)],
 [(.78,-2,.3,.57),(1.09,-1.24,.51,.57),(1.42,-.54,.28,.66),(1.68,1.76,.06,.92)],
 [(.94,-2,.31,.57),(1.46,-1,.34,.61),(1.58,.34,.24,.68),(1.18,1.36,.28,.6),(.48,1.82,.14,.51)],
 [(1.52,-2,.31,.57),(.44,-.16,.41,.64),(.58,.27,.4,.61),(1.68,1.77,.11,.84)],
 [(.73,-2,.3,.57),(1.36,-1.25,.44,.58),(1.5,.35,.28,.7),(1.07,1.43,.2,.59),(.75,1.77,.04,.54)],
 [(.5,-2,.31,.57),(.64,-.86,.49,.6),(1.22,.54,.28,.6),(1.74,2.09,.07,.76)],
 [(.47,-2,.3,.57),(.56,.06,.31,.53),(1.6,1.02,.33,.55),(1.72,1.55,.09,.62)],
 [(.56,-2,.28,.57),(.46,-.23,.34,.7),(1.37,.85,.44,.49),(1.64,2.16,.07,.58)],
 [(1.29,-2,.3,.57),(1.29,-.84,.41,.61),(1.26,.94,.32,.52),(1.09,2.17,.05,.44)],
 [(1.38,-2,.31,.57),(1.21,-1,.42,.66),(1.13,.33,.25,.64),(1.4,1.79,.12,.77)],
 [(1.5,-2,.3,.57),(1.31,-.49,.34,.62),(.96,.88,.49,.71),(.81,1.99,.07,.62)],
 [(.45,-2,.3,.57),(.59,-1.41,.42,.59),(.49,.45,.23,.55),(.29,2.16,.09,.46)],
 [(.83,-2,.29,.57),(1.44,-1.24,.3,.61),(1.54,.43,.3,.61),(.93,1.47,.25,.49),(.21,1.93,.11,.49)],
 [(1.17,-2,.3,.57),(1.42,-1.55,.36,.64),(1.53,-.85,.31,.74),(1.37,.88,.06,.98)]]
 profile=profiles[i%14];jet=profile[0][0]
 f.write(struct.pack('<ffff',-jet,jet,0.,0.))
 # layered keel, intake, canopy and rail gun
 nose=2.27 if kind in 'AWVTYIL' else 1.59+.22*edition
 shell([(0,-1.86,.54,.25,.2),(0,-1.04,.6,.62,.36),(0,.36,.59,.53,.31),(0,nose,.41,.08,.07)],0)
 shell([(0,-1.37,.82,.21,.13),(0,-.31,.93,.47,.39),(0,.46,.83,.36,.26),(0,1.27,.54,.09,.055)],1)
 shell([(0,-.44,1.18,.34,.06),(0,.36,1.03,.3,.083),(0,1.13,.63,.06,.024)],4)
 shell([(0,1.02,.662,.13,.026),(0,nose,.49,.055,.02)],2)
 for side in [-1,1]:
  pts=[]
  for j,(x,y,w,z) in enumerate(profile):
   if j and edition: x+=.09*math.sin(j*2.3);z+=.1*edition*math.sin(j*1.9)
   if side==1 and kind in 'NQL' and j:y+=.48 if kind!='L' else -.68
   pts.append((x*side,y,z,w,.28 if j==0 else w*.66))
  shell(pts,1 if kit==4 else 2 if kit==5 else 0)
  shell([(x,y,z+h*.88,.34*w,.036) for x,y,z,w,h in pts],2 if edition==0 else 1)
  shell([(x,y,z+h*.88+.035,.105*w,.019) for x,y,z,w,h in pts],3)
  def foil(u,v,span,sweep,rise,k,width):
   shell([(side*span,u+sweep,.58+rise,.09,.055),(side*span*.74,u+sweep*.73,.55+rise*.71,width,.08),(side*.27,v,.57,.21,.14)],k) if sweep+u<v else shell([(side*.27,v,.57,.21,.14),(side*span*.74,u+sweep*.73,.55+rise*.71,width,.08),(side*span,u+sweep,.58+rise,.09,.055)],k)
  y=.55 if kind in 'WTM' else -.31
  foil(y,y,1.66,-1.08 if kind in 'AQIVMC' else .71,.12,0,.44)
  if kind in 'HOQLN':foil(-1.41,-1.29,1.51,-.43,.18,1,.36)
  if kind in 'TIL' or edition==2:foil(1.66,1.73,1.73,-.68,.12,0,.32)
  if edition==1:foil(.64,.6,1.82,-1.9,.64,2,.23)
  if kind=='N':foil(-.46,-side*1.13,1.35,side*.95,.27,2,.32)
  x=side*jet
  part(x,-1.76,.56,.56,.62,.53,1)
  for y,r,k in [(-2.01,.284,4),(-2.08,.238,1),(-2.14,.184,3),(-2.17,.12,2)]:
   part(x,y,.57,.066,r*2,r*2,k,12);parts[-1].rotation_euler.z=math.pi/2
  for j in range(3):part(x,-1.92+j*.11,.86,.36,.058,.055,4)
  fin=.2+.09*(i%4)
  shell([(x,-1.97,.83,.044,.075),(x+side*.12,-1.72,.95+fin,.06,fin*.54),(pts[1][0],-1.05,.77,.033,.05)],0 if edition!=1 else 2)
  # Eight distinct aero kits, within the same collision envelope
  if kit==0:
   part(side*.47,-1.5,1.02,.12,.42,.81,1)
   part(side*1.58,-1.6,1.39,.1,.65,.41,0)
   if side==1:
    part(0,-1.58,1.34,3.16,.5,.15,0,0,-.13)
    part(0,-1.83,1.39,3,.08,.074,2)
    part(0,-1.85,1.3,2.64,.08,.06,3)
  elif kit==1:
   shell([(side*.48,-.93,.44,.31,.23),(side*.7,.29,.48,.33,.31),(side*.83,1.89,.51,.18,.19),(side*.88,2.29,.62,.035,.038)],0)
   part(side*.78,1.04,.718,.095,1.26,.066,3,0,-.05)
   foil(-.91,-.62,1.72,-.97,.67,1,.32)
  elif kit==2:
   shell([(side*1.58,-1.64,1.58,.04,.07),(side*1.19,-1.17,1.21,.16,.5),(side*.47,.25,.59,.22,.1)],2)
   shell([(side*1.63,-1.64,1.62,.06,.04),(side*1.24,-1.16,1.45,.09,.16),(side*.53,.04,.73,.12,.07)],0)
   foil(.98,.99,1.8,-.65,-.12,3,.24)
  elif kit==3:
   foil(.95,1.3,1.69,-2.36,.1,0,.55)
   foil(.86,1.15,1.68,-2.56,.29,2,.23)
   part(side*1.65,-1.47,.83,.21,.86,.24,1)
   part(side*1.65,-1.47,.97,.085,.66,.04,3)
  elif kit==4:
   foil(-.73,-1.2,1.72,1.98,.04,0,.35)
   shell([(side*.26,-1.79,.74,.22,.13),(side*.53,-.56,.85,.25,.32),(side*.38,.91,.67,.08,.08)],0)
   if side==1:
    shell([(0,-2.11,1.61,.052,.12),(0,-1.42,1.22,.1,.53),(0,-.79,1.05,.11,.12)],0)
  elif kit==5:
   for j in range(3):
    foil(.69-j*.48,.94-j*.46,1.76-j*.14,-1.64,.38+j*.14,0 if j!=1 else 1,.26)
   part(side*.54,-.6,.91,.18,1.46,.14,0)
  elif kit==6:
   part(side*1.29,-.51,.75,.44,1.32,.57,1,12);parts[-1].rotation_euler.z=math.pi/2
   shell([(side*1.27,-1.67,.82,.13,.19),(side*1.32,-.41,.77,.39,.43),(side*1.21,1.55,.62,.13,.14)],0)
   for j in range(4):part(side*1.31,-.65+.16*j,1.13,.46,.086,.06,2)
  else:
   foil(.6,.97,1.72,-2.54,.72,0,.33)
   foil(1.36,1.2,1.67,-.39,.29,2,.19)
   part(side*1.7,-1.86,1.3,.12,.5,.23,3)
  part(side*.47,-.55,.87,.074,1.09,.061,3,0,-.15)
 part(0,-.43,1.22,.47,.61,.27,0)
 for t in range(1+a%3):
  x=(t-a%3/2)*.19
  part(x,.08,1.35,.16,1.14+.11*d,.18,4)
  part(x,.21,1.44,.07,.73,.04,3)
  part(x,.61+.055*d,1.35,.18,.19,.2,1)
  part(x,.72+.055*d,1.35,.12,.05,.12,3)
 b.ops.object.select_all(action='DESELECT')
 for o in parts:o.select_set(True)
 b.ops.object.join();o=b.context.object;o.name='Vector %02d'%(i+1)
 b.ops.object.transform_apply(location=True,rotation=True,scale=True)
 mesh=o.data;mesh.calc_loop_triangles()
 f.write(struct.pack('<i',len(mesh.loop_triangles)*3))
 for tri in mesh.loop_triangles:
  c=palette[mats.index(mesh.materials[tri.material_index])]
  for v in reversed(tri.vertices):
   x,y,z=mesh.vertices[v].co;f.write(struct.pack('<fffBBB',x,z,y,*[int(k*255) for k in c]))
 o.location=(5*(i%8),6*(i//8),0)
f.close()
b.ops.wm.save_as_mainfile(filepath=os.path.abspath('Tools/Fleet.blend'))









