import bpy, bmesh, math, random, sys, os
HERE=os.path.dirname(os.path.abspath(__file__))
from mathutils import Vector, Matrix, Euler
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene; ROOT=scene.collection; target=[ROOT]; FD='/System/Library/Fonts/Supplemental/'
def rgb(h,k=1):
    h=h.lstrip('#'); c=[int(h[i:i+2],16)/255 for i in (0,2,4)]
    return tuple((v/12.92 if v<=.04045 else ((v+.055)/1.055)**2.4)*k for v in c)+(1,)
def mat(name,color='#ffffff',rough=.35,metal=0,coat=0,trans=0,emit=0,sss=0,ior=1.45,ecol=None,sheen=0,bump=None):
    m=bpy.data.materials.new(name); m.use_nodes=True; n=m.node_tree; b=n.nodes['Principled BSDF']; I=b.inputs
    I['Base Color'].default_value=rgb(color); I['Roughness'].default_value=rough; I['Metallic'].default_value=metal; I['Coat Weight'].default_value=coat; I['Coat Roughness'].default_value=.05
    I['Transmission Weight'].default_value=trans; I['IOR'].default_value=ior; I['Sheen Weight'].default_value=sheen
    if sss: I['Subsurface Weight'].default_value=sss; I['Subsurface Radius'].default_value=(.2,.1,.08)
    if emit: I['Emission Color'].default_value=rgb(ecol or color); I['Emission Strength'].default_value=emit
    if bump:
        t=n.nodes.new('ShaderNodeTexNoise'); t.inputs['Scale'].default_value=bump[0]; t.inputs['Detail'].default_value=5; u=n.nodes.new('ShaderNodeBump'); u.inputs['Strength'].default_value=bump[1]
        n.links.new(t.outputs[0],u.inputs['Height']); n.links.new(u.outputs[0],I['Normal'])
    return m
def ramp_mat(m,kind,colors,scale=(1,1,1),tex=4,coord='Object',emit=0,**kw):
    n=m.node_tree; b=n.nodes['Principled BSDF']; c=n.nodes.new('ShaderNodeTexCoord'); mp=n.nodes.new('ShaderNodeMapping'); mp.inputs['Scale'].default_value=scale
    t=n.nodes.new({'noise':'ShaderNodeTexNoise','wave':'ShaderNodeTexWave'}[kind]); t.inputs['Scale'].default_value=tex
    for k,v in kw.items(): t.inputs[k].default_value=v
    r=n.nodes.new('ShaderNodeValToRGB'); e=r.color_ramp.elements
    while len(e)<len(colors): e.new(.5)
    for i,(p,h) in enumerate(colors): e[i].position=p; e[i].color=rgb(h)
    L=n.links.new; L(c.outputs[coord],mp.inputs[0]); L(mp.outputs[0],t.inputs['Vector']); L(t.outputs['Fac' if 'Fac' in t.outputs else 0],r.inputs[0]); L(r.outputs[0],b.inputs['Base Color'])
    if emit: L(r.outputs[0],b.inputs['Emission Color']); b.inputs['Emission Strength'].default_value=emit
    return m
def stripes(name,a,b_,k=1.6,arms=2,rough=.18,coat=1,emit=0):
    m=mat(name,a,rough,coat=coat); n=m.node_tree; b=n.nodes['Principled BSDF']; N=n.nodes.new; L=n.links.new
    c=N('ShaderNodeTexCoord'); s=N('ShaderNodeSeparateXYZ'); L(c.outputs['Object'],s.inputs[0])
    def M(op,x,y): o=N('ShaderNodeMath'); o.operation=op; [L(v,o.inputs[i]) if hasattr(v,'links') else setattr(o.inputs[i],'default_value',v) for i,v in enumerate((x,y))]; return o.outputs[0]
    f=M('ADD',M('MULTIPLY',s.outputs[2],k),M('MULTIPLY',M('ARCTAN2',s.outputs[1],s.outputs[0]),arms/(2*math.pi))); g=M('GREATER_THAN',M('FRACT',f,0),.5)
    x=N('ShaderNodeMix'); x.data_type='RGBA'; L(g,x.inputs[0]); x.inputs[6].default_value=rgb(a); x.inputs[7].default_value=rgb(b_); L(x.outputs[2],b.inputs['Base Color'])
    return m
def link(o,m,loc=(0,0,0),rot=(0,0,0),scale=(1,1,1)):
    if m and o.data: o.data.materials.append(m)
    o.location=loc; o.rotation_euler=[math.radians(v) for v in rot]; o.scale=scale if hasattr(scale,'__len__') else (scale,)*3; target[-1].objects.link(o); return o
def fin(bm,m,smooth=True,ang=40,**k):
    me=bpy.data.meshes.new('m'); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(me); bm.free()
    if smooth:
        for p in me.polygons: p.use_smooth=True
        me.set_sharp_from_angle(angle=math.radians(ang))
    return link(bpy.data.objects.new('o',me),m,**k)
def ball(r,m,seg=40,**k):
    seg=low(seg); bm=bmesh.new(); bmesh.ops.create_uvsphere(bm,u_segments=seg,v_segments=seg//2,radius=r); return fin(bm,m,ang=180,**k)
def lathe(prof,m,seg=64,closed=False,smooth=True,wave=None,ang=40,**k):
    seg=low(seg) if smooth else seg; bm=bmesh.new(); rows=[]
    for r,z in prof:
        row=[]
        for i in range(seg):
            a=2*math.pi*i/seg; q=r*(1+(wave[1]*math.cos(a*wave[0]) if wave else 0)); row.append(bm.verts.new((q*math.cos(a),q*math.sin(a),z)))
        rows.append(row)
    n=len(rows)
    for j in range(n if closed else n-1):
        for i in range(seg): bm.faces.new((rows[j][i],rows[j][(i+1)%seg],rows[(j+1)%n][(i+1)%seg],rows[(j+1)%n][i]))
    if not closed:
        for row in (rows[0],rows[-1]): bm.faces.new(row)
    return fin(bm,m,smooth,ang,**k)
def torus(R,r,m,seg=72,sides=20,**k):
    sides=sides if LOD==1 else 8
    return lathe([(R+r*math.cos(2*math.pi*i/sides),r*math.sin(2*math.pi*i/sides)) for i in range(sides)],m,seg,True,ang=180,**k)
def cyl(r,h,m,bev=.03,seg=56,**k):
    p=[(r-bev+bev*math.sin(t*math.pi/8),-h/2+bev-bev*math.cos(t*math.pi/8)) for t in range(5)]; p+=[(x,-z) for x,z in reversed(p)]; return lathe(p,m,seg,ang=50,**k)
def box(size,m,bev=.04,**k):
    bm=bmesh.new(); bmesh.ops.create_cube(bm,size=1); bmesh.ops.scale(bm,vec=size,verts=bm.verts)
    if bev: bmesh.ops.bevel(bm,geom=bm.edges[:]+bm.verts[:],offset=bev,segments=4 if LOD==1 else 2,profile=.5,affect='EDGES')
    return fin(bm,m,ang=50,**k)
def plate(pts,m,depth=.1,bev=.03,face=True,**k):
    c=bpy.data.curves.new('p','CURVE'); c.dimensions='2D'; c.fill_mode='BOTH'; s=c.splines.new('POLY'); s.points.add(len(pts)-1)
    for q,(x,y) in zip(s.points,pts): q.co=(x,y,0,1)
    s.use_cyclic_u=True; c.extrude=depth; c.bevel_depth=bev; c.bevel_resolution=3 if LOD==1 else 1; c.offset=-bev
    r=k.pop('rot',(0,0,0)); return link(bpy.data.objects.new('plate',c),m,rot=(90+r[0],r[1],r[2]) if face else r,**k)
def tube(pts,r,m,cyc=False,smooth=False,taper=None,**k):
    c=bpy.data.curves.new('t','CURVE'); c.dimensions='3D'; s=c.splines.new('NURBS' if smooth else 'POLY'); s.points.add(len(pts)-1)
    for i,(q,p) in enumerate(zip(s.points,pts)): q.co=(*p,1); q.radius=taper(i/(len(pts)-1)) if taper else 1
    s.use_cyclic_u=cyc
    if smooth: s.use_endpoint_u=True; s.order_u=4
    c.bevel_depth=r; c.bevel_resolution=6 if LOD==1 else 1; c.use_fill_caps=True; return link(bpy.data.objects.new('tube',c),m,**k)
LOD=float(os.environ.get('LOD','1'))
def low(seg): return seg if seg<=12 else max(12,int(seg*LOD))
fonts={}
def text(s,m,size=1,font='Arial Rounded Bold.ttf',depth=.08,bev=.025,sp=1,**k):
    c=bpy.data.curves.new('txt','FONT'); c.resolution_u=12 if LOD==1 else 3; c.body=s; c.size=size; c.extrude=depth; c.bevel_depth=bev; c.bevel_resolution=3 if LOD==1 else 1; c.align_x='CENTER'; c.align_y='CENTER'; c.space_character=sp
    c.font=fonts.setdefault(font,None) or fonts.__setitem__(font,bpy.data.fonts.load(os.path.join(FD,font))) or fonts[font]
    r=k.pop('rot',(0,0,0)); return link(bpy.data.objects.new('txt',c),m,rot=(90+r[0],r[1],r[2]),**k)
def group(name,build):
    c=bpy.data.collections.new(name); target.append(c); build(); target.pop(); return c
def put(col,loc=(0,0,0),rot=(0,0,0),scale=1):
    e=bpy.data.objects.new('i_'+col.name,None); e.instance_type='COLLECTION'; e.instance_collection=col; return link(e,None,loc,rot,scale)
def ngon(n,r,off=90): return [(r*math.cos(math.radians(off+360*i/n)),r*math.sin(math.radians(off+360*i/n))) for i in range(n)]
def star(n,R,r,off=90): return [((R if i%2==0 else r)*math.cos(math.radians(off+180*i/n)),(R if i%2==0 else r)*math.sin(math.radians(off+180*i/n))) for i in range(2*n)]
def rounded(w,h,r,n=6):
    o=[]
    for cx,cy,a in ((w-r,h-r,0),(-w+r,h-r,90),(-w+r,-h+r,180),(w-r,-h+r,270)): o+=[(cx+r*math.cos(math.radians(a+90*i/n)),cy+r*math.sin(math.radians(a+90*i/n))) for i in range(n+1)]
    return o
SEVEN=[(-.44,.52),(.44,.52),(.44,.27),(.08,-.56),(-.24,-.56),(.10,.22),(-.26,.22),(-.26,.12),(-.44,.12)]
CW,RH,RR=1.5,1.45,4.5
def reels(syms,grid,drum,cell,win,line,sep):
    """Curved drums with a tile behind every symbol; the winning row steps forward."""
    bm=bmesh.new(); n=40
    vs=[[bm.verts.new((x,RR-RR*math.cos(a),RR*math.sin(a))) for x in (-3.78,3.78)] for a in [math.radians(-36+72*i/n) for i in range(n+1)]]
    for i in range(n): bm.faces.new((*vs[i],*reversed(vs[i+1])))
    fin(bm,drum,ang=180)
    for x in range(6): tube([((x-2.5)*CW,RR-(RR+.03)*math.cos(math.radians(a)),(RR+.03)*math.sin(math.radians(a))) for a in range(-34,35,2)],.045,sep)
    for r in range(3):
        a=(1-r)*RH/RR
        for c in range(5):
            w=(c,r) in line; back=Vector((( c-2)*CW,RR-RR*math.cos(a),RR*math.sin(a))); out=Vector((0,-math.cos(a),math.sin(a)))
            plate(rounded(.67,.64,.16),win if w else cell,.03,.025,loc=back+out*.03,rot=(-math.degrees(a),0,0))
            put(syms[grid[r][c]],back+out*(.62 if w else .36),(-math.degrees(a)*.7,0,-9 if not w else -5),1.16 if w else .98)
def arrows(m,R,r,**k):
    for s in (0,180):
        P=lambda d:(R*math.cos(math.radians(d+s)),0,R*math.sin(math.radians(d+s)))
        o=tube([P(d) for d in range(150,34,-4)],r,m,loc=k['loc']); t=Vector(P(26)); cone=lathe([(r*2.5,-r*2.2),(.001,r*2.6)],m,24,loc=Vector(k['loc'])+t); v=(Vector(P(16))-Vector(P(36))).normalized(); cone.rotation_mode='QUATERNION'; cone.rotation_quaternion=v.to_track_quat('Z','Y')
def area(loc,size,power,color,look=(0,0,0)):
    l=bpy.data.lights.new('a','AREA'); l.size=size; l.energy=power; l.color=rgb(color)[:3]; o=bpy.data.objects.new('a',l); ROOT.objects.link(o); o.location=loc; o.rotation_euler=(Vector(look)-Vector(loc)).to_track_quat('-Z','Y').to_euler(); o.visible_camera=False; return o
def point(loc,power,color,r=.2):
    l=bpy.data.lights.new('p','POINT'); l.energy=power; l.color=rgb(color)[:3]; l.shadow_soft_size=r; o=bpy.data.objects.new('p',l); ROOT.objects.link(o); o.location=loc
def sky(stops,strength=1):
    w=bpy.data.worlds.new('w'); scene.world=w; w.use_nodes=True; n=w.node_tree; N=n.nodes.new; b=n.nodes.get('Background') or N('ShaderNodeBackground'); c=N('ShaderNodeTexCoord'); s=N('ShaderNodeSeparateXYZ'); r=N('ShaderNodeValToRGB'); mr=N('ShaderNodeMapRange'); mr.inputs[1].default_value=-.25; mr.inputs[2].default_value=.45
    e=r.color_ramp.elements
    while len(e)<len(stops): e.new(.5)
    for i,(p,h) in enumerate(stops): e[i].position=p; e[i].color=rgb(h)
    L=n.links.new; L(c.outputs['Generated'],s.inputs[0]); L(s.outputs[2],mr.inputs[0]); L(mr.outputs[0],r.inputs[0]); L(r.outputs[0],b.inputs[0]); b.inputs[1].default_value=strength
def finish(name,pos=(-1.9,-17,.9),look=(.12,0,.12),lens=45,expo=0,view='AgX',contrast='AgX - Medium High Contrast'):
    a=sys.argv[sys.argv.index('--')+1:]; pct,spp=int(a[0]),int(a[1])
    c=bpy.data.cameras.new('c'); c.lens=lens; c.dof.use_dof=True; c.dof.focus_distance=(Vector(pos)-Vector((0,-.4,0))).length; c.dof.aperture_fstop=1.1; o=bpy.data.objects.new('c',c); ROOT.objects.link(o); o.location=pos; o.rotation_euler=(Vector(look)-Vector(pos)).to_track_quat('-Z','Y').to_euler(); scene.camera=o
    R=scene.render; R.engine='CYCLES'; R.resolution_x,R.resolution_y=1920,1080; R.resolution_percentage=pct; C=scene.cycles; C.samples=spp; C.use_adaptive_sampling=True; C.adaptive_threshold=.02; C.use_denoising=True; C.max_bounces=8; C.transmission_bounces=6; C.sample_clamp_indirect=6; C.caustics_reflective=C.caustics_refractive=False
    p=bpy.context.preferences.addons['cycles'].preferences; p.compute_device_type='METAL'; p.get_devices()
    for d in p.devices: d.use=d.type=='METAL'
    C.device='GPU'; V=scene.view_settings; V.view_transform=view; V.exposure=expo
    try: V.look=contrast
    except TypeError as err: print('LOOK',err)
    R.filepath=f'{HERE}/{name}_raw.png'
    if os.environ.get('CORNER'):
        R.use_border=True; R.use_crop_to_border=True; R.border_min_x,R.border_max_x,R.border_min_y,R.border_max_y=.8,1,.1,.4; R.filepath=f'{HERE}/{name}_corner.png'
    bpy.ops.wm.save_as_mainfile(filepath=f'{HERE}/{name}.blend'); bpy.ops.render.render(write_still=True); print('RESULT',name,len(bpy.data.objects))
