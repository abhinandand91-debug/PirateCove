"""Builds the light game models, bakes their textures and exports them for Unity.
Run: LOD=0.45 Blender -b --factory-startup -P game_models.py"""
import os, sys, zlib, struct
HERE=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,HERE)
import numpy as np, functools
print=functools.partial(print,flush=True)
SRC=open(HERE+'/pirate_concept.py').read()
FONT=os.path.join(HERE,'../../Assets/_Project/Art/Fonts/Cinzel-Black.ttf'); ART=os.path.join(HERE,'../../Assets/_Project/Art')
SRC=SRC.replace("mat('gold','#ffb52e'","mat('gold','#ffc24d'").replace("'#ffc24d',.22,1)","'#ffc24d',.30,.55)").replace("'Futura.ttc'",'FONT').replace("'Luminari.ttf'",'FONT')
exec(SRC[:SRC.index("S={'t'")])                      # materials and symbol builders
def coin(): lathe([(.165,-.018),(.19,-.030),(.24,-.022),(.24,.022),(.19,.030),(.165,.018)],GOLD,12,ang=50)
COIN=group('coin_light',coin)
exec(SRC[SRC.index("def rope("):SRC.index("for z in (2.60")].replace("turns*2.2","turns*1.0").replace("i*.62","i*1.36"))
exec(SRC[SRC.index("def barrel():"):SRC.index("BR=group")]); exec("leaf=mat('leaf','#2f9a3a',.45,coat=.3,sss=.1)\n"+SRC[SRC.index("def palm():"):SRC.index("PM=group")])

def chest_body():
    box((1.04,.62,.50),WL,.04,loc=(0,0,-.17)); [box((.11,.67,.53),GOLD,.025,loc=(x,0,-.17)) for x in (-.38,.38)]; box((1.08,.67,.07),GOLD,.025,loc=(0,0,.05))
    random.seed(3)
    for i in range(34):
        x=random.uniform(-.38,.38); y=random.uniform(-.22,.2); put(COIN,(x,y,.05+.09*(1-(x/.5)**2)*(1-(y/.38)**2)),(random.uniform(-40,40),random.uniform(-40,40),random.random()*360),.55)
    lathe([(.001,-.5),(.5,.16),(.34,.38)],RUBY,8,smooth=False,loc=(-.18,-.08,.19),rot=(20,14,0),scale=.24); lathe([(.001,-.5),(.5,.16),(.34,.38)],EMER,8,smooth=False,loc=(.20,-.06,.18),rot=(-10,-20,0),scale=.22)
    plate(rounded(.10,.11,.04),GOLD,.03,.02,loc=(0,-.36,-.03)); ball(.03,BLK,12,loc=(0,-.415,-.03))
def arch(ry,rz,d,m,x=0): plate([(ry*math.cos(math.radians(a))-.32,rz*math.sin(math.radians(a))) for a in range(0,181,15)],m,d,.015,face=False,rot=(90,0,90),loc=(x,0,0))
def chest_lid():
    arch(.31,.33,.505,WL); [arch(.335,.355,.055,GOLD,x) for x in (-.38,0,.38)]; box((1.08,.67,.05),GOLD,.02,loc=(0,-.32,.0)); box((.98,.57,.04),DW,.01,loc=(0,-.32,-.015)); plate(rounded(.08,.08,.03),GOLD,.03,.02,loc=(0,-.67,.0))
def frame():
    for z in (2.60,-2.60): box((9.3,.9,.72),WD,.10,loc=(0,.05,z)); rope((-4.1,-.52,z-.40*(1 if z>0 else -1)),(4.1,-.52,z-.40*(1 if z>0 else -1)))
    for x in (-4.28,4.28):
        s=1 if x>0 else -1; box((.72,.9,5.6),WV,.10,loc=(x,.05,0)); rope((x-.40*s,-.52,-2.2),(x-.40*s,-.52,2.2))
        for z in (-2.6,2.6): box((.92,1.05,.92),OG,.12,loc=(x,.02,z)); ball(.17,GOLD,24,loc=(x,-.54,z),scale=(1,.5,1)); [ball(.05,GOLD,12,loc=(x+a*.33,-.51,z+b*.33)) for a in (-1,1) for b in (-1,1)]
def sign():
    plate([(-3.5,.52),(-2.9,.68),(2.9,.62),(3.45,.70),(3.2,.05),(3.5,-.58),(2.4,-.52),(-3.1,-.64),(-3.55,-.50),(-3.3,.0)],WL,.12,.05,loc=(0,-.2,3.62))
    text('PIRATE COVE',GOLD,.90,FONT,.09,.03,1.02,loc=(0,-.50,3.60)); text('PIRATE COVE',BLK,.90,FONT,.05,.07,1.02,loc=(.02,-.38,3.57)); [ball(.10,IRON,20,loc=(x,-.36,3.62),scale=(1,.5,1)) for x in (-3.15,3.12)]
def drum():
    n=16; bm=bmesh.new(); vs=[[bm.verts.new((x,RR-RR*math.cos(a),RR*math.sin(a))) for x in (-3.92,3.92)] for a in [math.radians(-38+76*i/n) for i in range(n+1)]]
    for i in range(n): bm.faces.new((*vs[i],*reversed(vs[i+1])))
    fin(bm,mat('drum','#0d3a42',.5),ang=180)
    for x in range(6): tube([((x-2.5)*CW,RR-(RR+.03)*math.cos(math.radians(a)),(RR+.03)*math.sin(math.radians(a))) for a in range(-34,35,4)],.045,OG)
def tile(): plate(rounded(.67,.62,.16),mat('cell','#14606a',.4),.03,.025)
def button_base(): cyl(1.0,.4,WL,.12,rot=(90,0,0)); torus(.93,.12,GOLD,loc=(0,-.2,0),rot=(90,0,0)); [ball(.05,IRON,12,loc=(.93*math.cos(a*.785),-.32,.93*math.sin(a*.785))) for a in range(8)]
def button_cap(): ball(.80,RED,64,loc=(0,-.14,0),scale=(1,.42,1))
def button_arrows(): arrows(CREAM,.61,.042,loc=(0,-.43,0))
def button_label(): text('SPIN',CREAM,.40,FONT,.04,.008,1.05,loc=(0,-.50,0))
SYMBOLS={'Chest':(chest_body,5000),'ChestLid':(chest_lid,1500),'Seven':(seven,1200),'Skull':(skull,3500),'Compass':(compass,3000),'Anchor':(anchor,3500),'Bomb':(bomb,2500),'Ruby':(gem(RUBY),500),'Emerald':(gem(EMER),500),'Wild':(wild,4500),'Coin':(coin,160)}
MACHINE={'Frame':(frame,16000),'Sign':(sign,9000),'Drum':(drum,3000),'Tile':(tile,300),'ButtonBase':(button_base,2000),'ButtonCap':(button_cap,1200),'ButtonArrows':(button_arrows,1000),'ButtonLabel':(button_label,3000),'Palm':(palm,3500),'Barrel':(barrel,1800)}

def tris(me): me.calc_loop_triangles(); return len(me.loop_triangles)
DONE=[]
def flatten(name,build,budget):
    col=group(name+'_src',build); ROOT.children.link(col); bpy.context.view_layer.update(); dg=bpy.context.evaluated_depsgraph_get(); bm=bmesh.new(); mats=[]
    found=[(inst.object.original,inst.matrix_world.copy()) for inst in dg.object_instances if inst.object.type in {'MESH','CURVE','FONT'} and inst.object.original not in DONE]
    # Blender lists a curve twice, as itself and as its mesh; keep one
    found={(source.name,tuple(round(v,5) for row in matrix for v in row)):(source,matrix) for source,matrix in found}.values()
    for source,matrix in found:
        me=bpy.data.meshes.new_from_object(source.evaluated_get(dg),depsgraph=dg); me.transform(matrix)
        if matrix.determinant()<0: me.flip_normals()
        remap=[]
        for m in me.materials:
            m=m.original if m else None
            if m not in mats: mats.append(m)
            remap.append(mats.index(m))
        for p in me.polygons: p.material_index=remap[p.material_index] if remap else 0
        bm.from_mesh(me); bpy.data.meshes.remove(me)
    ROOT.children.unlink(col); me=bpy.data.meshes.new(name); bmesh.ops.triangulate(bm,faces=bm.faces); bm.to_mesh(me); bm.free()
    for m in mats: me.materials.append(m)
    for layer in list(me.uv_layers): me.uv_layers.remove(layer)
    me.uv_layers.new(name='UVMap'); o=bpy.data.objects.new(name,me); ROOT.objects.link(o); DONE.append(o); before=tris(me)
    if before>budget:
        bpy.context.view_layer.objects.active=o; d=o.modifiers.new('d','DECIMATE'); d.ratio=budget/before; bpy.ops.object.modifier_apply(modifier='d')
    print('MODEL',name,before,'->',tris(o.data),'mats',len(mats)); return o

def png(path,rgba):
    h,w,_=rgba.shape; raw=b''.join(b'\0'+row.tobytes() for row in rgba[::-1])
    chunk=lambda t,d: struct.pack('>I',len(d))+t+d+struct.pack('>I',zlib.crc32(t+d))
    open(path,'wb').write(b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',w,h,8,6,0,0,0))+chunk(b'IDAT',zlib.compress(raw,6))+chunk(b'IEND',b''))
def select(objs):
    for o in ROOT.objects: o.select_set(o in objs)
    bpy.context.view_layer.objects.active=objs[0]
def bake(objs,label,size):
    small={o:.30 for o in objs if o.name=='Palm'}|{o:.55 for o in objs if o.name in('Barrel','Drum')}|{o:1.6 for o in objs if o.name in('Tile','Sign','ButtonCap')}
    for o,k in small.items(): o.data.transform(Matrix.Scale(k,4))
    select(objs); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=math.radians(66),island_margin=.0025,area_weight=0,correct_aspect=True,scale_to_bounds=False); bpy.ops.object.mode_set(mode='OBJECT')
    for o,k in small.items(): o.data.transform(Matrix.Scale(1/k,4))
    for i,o in enumerate(objs): o.location=(i*30,0,0)                        # apart, so they do not shade each other
    mats={m for o in objs for m in o.data.materials}; out={}
    R=scene.render; R.engine='CYCLES'; p=bpy.context.preferences.addons['cycles'].preferences; p.compute_device_type='METAL'; p.get_devices()
    for d in p.devices: d.use=d.type=='METAL'
    scene.cycles.device='GPU'; scene.cycles.use_denoising=False; w=bpy.data.worlds.new('w'); scene.world=w; w.light_settings.distance=.6
    for kind in ('colour','surface','ao'):
        img=bpy.data.images.new(label+kind,size,size); img.colorspace_settings.name='sRGB' if kind=='colour' else 'Non-Color'; undo=[]
        for m in mats:
            m.use_nodes=True; T=m.node_tree; n=T.nodes; t=n.new('ShaderNodeTexImage'); t.image=img; n.active=t; b=next(q for q in n if q.type=='BSDF_PRINCIPLED'); o=next(q for q in n if q.type=='OUTPUT_MATERIAL')
            if kind=='ao': continue
            e=n.new('ShaderNodeEmission'); s=b.inputs['Base Color']
            if kind=='surface': e.inputs[0].default_value=(b.inputs['Metallic'].default_value,b.inputs['Roughness'].default_value,0,1)
            elif s.is_linked: T.links.new(s.links[0].from_socket,e.inputs[0])
            else: e.inputs[0].default_value=s.default_value
            T.links.new(e.outputs[0],o.inputs[0]); undo.append((T,b,o))
        scene.cycles.samples=48 if kind=='ao' else 4; bpy.ops.object.bake(type='AO' if kind=='ao' else 'EMIT',margin=8,use_clear=True)
        a=np.empty(size*size*4,dtype=np.float32); img.pixels.foreach_get(a); out[kind]=a.reshape(size,size,4)
        for T,b,o in undo: T.links.new(b.outputs[0],o.inputs[0])
    ao=out['ao'][...,:1]; col=out['colour'].copy(); col[...,:3]*=.38+.62*np.clip(ao*1.15,0,1); col[...,3]=1; sf=out['surface']; ms=np.dstack([sf[...,0]]*3+[1-sf[...,1]])
    for n,a in (('Albedo',col),('Surface',ms)): png(f'{ART}/Textures/T_{label}_{n}.png',(np.clip(a,0,1)*255+.5).astype(np.uint8))
    for o in objs: o.location=(0,0,0)
def export(objs,label):
    for o in objs: o.data.transform(Matrix.Rotation(math.pi,4,'Z'))        # so the front faces the camera in Unity
    select(objs); bpy.ops.export_scene.fbx(filepath=f'{ART}/Models/{label}.fbx',use_selection=True,object_types={'MESH'},apply_scale_options='FBX_SCALE_ALL',bake_space_transform=True,mesh_smooth_type='OFF',bake_anim=False,add_leaf_bones=False,path_mode='STRIP')
def copies(name,src,places):
    """One mesh made of many copies of baked models, so the pile is a single draw."""
    bm=bmesh.new()
    for o,m in places:
        me=o.data.copy(); me.transform(m); bm.from_mesh(me); bpy.data.meshes.remove(me)
    me=bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); me.materials.append(src); o=bpy.data.objects.new(name,me); ROOT.objects.link(o); print('MODEL',name,tris(me)); return o

if os.environ.get('TRACE'):
    import faulthandler; faulthandler.dump_traceback_later(150,exit=True)
sym=[flatten(n,b,t) for n,(b,t) in SYMBOLS.items()]; mac=[flatten(n,b,t) for n,(b,t) in MACHINE.items()]
bake(sym,'Symbols',2048); bake(mac,'Machine',2048)
one=[mat('Symbols'),mat('Machine')]
for objs,m in ((sym,one[0]),(mac,one[1])):
    for o in objs:
        o.data.materials.clear(); o.data.materials.append(m); o.data.polygons.foreach_set('material_index',[0]*len(o.data.polygons))
by={o.name:o for o in sym}
exec(SRC[SRC.index("def heap("):SRC.index("sand=mat(")])
random.seed(5); places=[]
while len(places)<460:
    c=random.choice((-5.6,4.6,0)); x=random.gauss(c,1.9 if c else 3); y=random.gauss(.0,1.5)
    if not -4.2<y<4: continue
    places.append((by['Coin'],Matrix.Translation((x,y,heap(x,y)+random.uniform(-.02,.10)))@Euler([math.radians(random.gauss(0,24)),math.radians(random.gauss(0,24)),random.random()*6.28]).to_matrix().to_4x4()@Matrix.Scale(random.uniform(1.15,1.65),4)))
for i in range(26):
    x=random.choice((-5.4,4.4,-1,1.5))+random.gauss(0,1.3); y=random.uniform(-3,.5); places.append((by[random.choice(('Ruby','Emerald'))],Matrix.Translation((x,y,heap(x,y)+.12))@Euler([random.uniform(.4,1.9),random.uniform(-.7,.7),random.random()*6.28]).to_matrix().to_4x4()@Matrix.Scale(random.uniform(.32,.55),4)))
sym.append(copies('Treasure',one[0],places))
bm=bmesh.new(); nx,ny=60,24; V=[[bm.verts.new((-30+60*i/nx,-7+17*j/ny,heap(-30+60*i/nx,-7+17*j/ny)-.06)) for i in range(nx+1)] for j in range(ny+1)]
for j in range(ny):
    for i in range(nx): bm.faces.new((V[j][i],V[j][i+1],V[j+1][i+1],V[j+1][i]))
sand=fin(bm,mat('Sand'),ang=180)
if sand.data.polygons[0].normal.z<0: sand.data.flip_normals()
sand.name=sand.data.name='Sand'; mac.append(sand)
export(sym,'Symbols'); export(mac,'Machine'); bpy.ops.wm.save_as_mainfile(filepath=HERE+'/PirateCoveModels.blend'); print('RESULT ok')
