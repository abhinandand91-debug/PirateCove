import sys,os; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from kit import *
random.seed(12)
def wood(n,a,b,s=(1,1,1),t=1.6): return ramp_mat(mat(n,a,.55,bump=(9,.25)),'wave',[(0,a),(.45,b),(1,a)],scale=s,tex=t,Distortion=7,Detail=3)
WD=wood('wood','#6b3515','#a65f2a',(.35,1,1)); WV=wood('woodv','#6b3515','#a65f2a',(1,1,.35)); WL=wood('woodl','#8a4c1f','#c98442',(.4,1,1)); DW=wood('woodd','#3a1b0b','#5a2d12',(.4,1,1))
GOLD=mat('gold','#ffb52e',.22,1); OG=mat('oldgold','#e0932a',.34,1); IRON=mat('iron','#30343c',.42,.9); BONE=mat('bone','#f3e6c8',.5,sss=.15); BLK=mat('black','#0c0b0d',.35,coat=.4); RED=mat('red','#d4182c',.2,coat=1); ROPE=mat('rope','#d2a566',.85,bump=(30,.4)); CREAM=mat('cream','#fff0cf',.4); TEAL=mat('teal','#0f6f78',.4,coat=.4); STEEL=mat('steel','#b9c4d0',.25,1)
RUBY=mat('ruby','#ff1238',.03,trans=.75,ior=1.7,emit=.35,ecol='#e00020'); EMER=mat('emer','#14e07a',.03,trans=.75,ior=1.6,emit=.3,ecol='#00b050'); SAPH=mat('saph','#2a7bff',.03,trans=.75,ior=1.7,emit=.35,ecol='#0a40ff')
def coin(): cyl(.24,.055,GOLD,.018,36); torus(.19,.014,GOLD,36,8,loc=(0,0,.028)); [plate(star(5,.12,.05),GOLD,.008,.008,face=False,loc=(0,0,.03))]
COIN=group('coin',coin)
def gem(m): return lambda: lathe([(.001,-.52),(.52,.16),(.52,.21),(.34,.40)],m,8,smooth=False,rot=(12,8,22))
def chest():
    box((1.04,.62,.46),WL,.04,loc=(0,0,-.28)); [box((.10,.66,.50),GOLD,.025,loc=(x,0,-.28)) for x in (-.40,.40)]; box((1.08,.66,.07),GOLD,.025,loc=(0,0,-.07))
    P=[(0,.27*0+0)]; 
    o=lathe([(.32,-.52),(.32,.52)],WL,40,loc=(0,.30,.26),rot=(0,90,0),scale=(.62,1,1)); [torus(.32,.05,GOLD,loc=(x,.30,.26),rot=(0,90,0),scale=(.62,1,1)) for x in (-.42,0,.42)]
    random.seed(3)
    for i in range(46): x=random.uniform(-.40,.40); y=random.uniform(-.24,.2); put(COIN,(x,y,-.02+.20*(1-(x/.5)**2)*(1-(y/.42)**2)+random.uniform(0,.03)),(random.uniform(-45,45),random.uniform(-45,45),random.random()*360),.52)
    lathe([(.001,-.5),(.5,.16),(.34,.38)],RUBY,8,smooth=False,loc=(-.18,-.16,.24),rot=(20,14,0),scale=.24); lathe([(.001,-.5),(.5,.16),(.34,.38)],EMER,8,smooth=False,loc=(.22,-.14,.20),rot=(-10,-20,0),scale=.22)
    plate(rounded(.10,.12,.04),GOLD,.03,.02,loc=(0,-.33,-.18)); ball(.03,BLK,12,loc=(0,-.385,-.17))
def compass():
    lathe([(.36,.10),(.50,.10),(.54,.04),(.54,-.08),(.48,-.13),(.36,-.13)],GOLD,72,closed=True,rot=(90,0,0)); cyl(.47,.12,CREAM,.01,rot=(90,0,0)); plate(star(4,.40,.10),TEAL,.01,.008,loc=(0,-.075,0)); plate(star(4,.26,.08,45),OG,.008,.006,loc=(0,-.07,0))
    plate([(0,.36),(.065,0),(-.065,0)],RED,.012,.01,loc=(0,-.12,0),rot=(0,28,0)); plate([(0,-.36),(.065,0),(-.065,0)],STEEL,.012,.01,loc=(0,-.12,0),rot=(0,28,0)); ball(.05,GOLD,20,loc=(0,-.13,0)); torus(.12,.032,GOLD,loc=(0,0,.65),rot=(90,0,0)); cyl(.07,.12,GOLD,.02,loc=(0,0,.54))
def anchor():
    box((.12,.12,.92),STEEL,.04,loc=(0,0,0)); torus(.13,.04,STEEL,loc=(0,0,.56),rot=(90,0,0)); cyl(.055,.66,WL,.02,loc=(0,0,.30),rot=(0,90,0)); [ball(.08,GOLD,20,loc=(s*.35,0,.30)) for s in (-1,1)]
    tube([(.46*math.cos(math.radians(a)),0,-.03+.46*math.sin(math.radians(a))) for a in range(205,336,5)],.075,STEEL)
    for s in (-1,1): plate([(0,.24),(.17,-.10),(-.17,-.10)],STEEL,.04,.03,loc=(s*.42,0,-.17),rot=(0,s*24,0))
    tube([(.13*math.sin(t*.7)*1.1,-.13*math.cos(t*.7),.42-t*.033) for t in range(27)],.028,ROPE,smooth=True)
def skull():
    ball(.40,BONE,48,loc=(0,0,.14),scale=(1,.95,.92)); box((.46,.42,.30),BONE,.12,loc=(0,-.10,-.24))
    for s in (-1,1): ball(.125,BLK,28,loc=(s*.155,-.325,.07),scale=(1,.55,1.05)); ball(.11,BONE,24,loc=(s*.25,-.24,-.09),scale=(1,.8,.8))
    plate([(0,.09),(.06,-.05),(-.06,-.05)],BLK,.02,.015,loc=(0,-.375,-.09)); [box((.018,.05,.13),BLK,0,loc=(x*.075,-.31,-.30)) for x in (-2,-1,0,1,2)]
    lathe([(.43,.0),(.45,.03),(.40,.24),(.2,.36),(.001,.39)],RED,48,loc=(0,.0,.17),scale=(1,.98,1)); torus(.42,.045,RED,loc=(0,0,.19),scale=(1,.98,1)); ball(.09,RED,20,loc=(.43,.05,.16)); [plate([(0,0),(.12,-.24),(.24,-.20)],RED,.015,.015,loc=(.42,.04,.15+d)) for d in (0,-.06)]
    [ball(.035,CREAM,12,loc=(.40*math.sin(a),-.40*math.cos(a),.34)) for a in (-.6,-.2,.2,.6)]
def bomb():
    ball(.42,BLK,56,loc=(0,0,-.10)); cyl(.13,.14,IRON,.03,loc=(.16,0,.31),rot=(0,24,0)); tube([(.18,0,.36),(.24,0,.48),(.36,0,.52),(.42,0,.60)],.03,ROPE,smooth=True)
    plate(star(8,.17,.07),mat('spark','#ffb020',.5,emit=4),.01,.01,loc=(.43,-.02,.62)); plate(star(8,.09,.04),mat('spark2','#fff2b0',.5,emit=5),.01,.01,loc=(.43,-.06,.62))
    ball(.115,BONE,24,loc=(0,-.385,-.05),scale=(1,.4,.9)); [ball(.032,BLK,12,loc=(s*.045,-.435,-.05)) for s in (-1,1)]; [tube([(-.17,-.385,-.05-.17*s-.05),(.17,-.385,-.05+.17*s-.05)],.026,BONE) for s in (-1,1)]
def seven(): plate(SEVEN,GOLD,.10,.06); plate([(x*.86,y*.88) for x,y in SEVEN],RED,.10,.045,loc=(0,-.07,0))
def wild():
    torus(.44,.065,WL,rot=(90,0,0)); torus(.44,.03,GOLD,loc=(0,-.055,0),rot=(90,0,0)); cyl(.15,.18,GOLD,.04,rot=(90,0,0))
    for i in range(8): a=i*math.pi/4; d=Vector((math.sin(a),0,math.cos(a))); lathe([(.03,.1),(.04,.25),(.03,.40),(.035,.50),(.055,.58),(.04,.67),(.001,.69)],WL,20,rot=(0,math.degrees(a),0))
    plate(rounded(.70,.20,.06),RED,.06,.04,loc=(0,-.13,0)); plate(rounded(.73,.23,.07),GOLD,.045,.03,loc=(0,-.10,0)); text('WILD',CREAM,.37,'Futura.ttc',.03,.012,loc=(0,-.26,-.005))
S={'t':group('chest',chest),'c':group('compass',compass),'a':group('anchor',anchor),'s':group('skull',skull),'b':group('bomb',bomb),'r':group('ruby',gem(RUBY)),'e':group('emer',gem(EMER)),'7':group('seven',seven),'w':group('wild',wild)}
line={(0,1),(1,1),(2,1),(3,1)}
reels(S,('sc7ar','wtttb','7ebcs'),mat('drum','#0d3a42',.5,coat=.3),mat('cell','#14606a',.4,coat=.5),mat('win','#ffb01f',.4,emit=.8,ecol='#ff9a10'),line,OG)
def rope(p,q,r=.13,turns=7):
    p,q=Vector(p),Vector(q); d=q-p; n=d.normalized(); u=n.cross(Vector((0,1,0))).normalized(); v=n.cross(u); N=int(d.length*turns*2.2)
    for k in range(3): tube([p+d*i/N+(u*math.cos(i*.62+k*2.094)+v*math.sin(i*.62+k*2.094))*r*.58 for i in range(N+1)],r*.58,ROPE)
for z in (2.60,-2.60): box((9.3,.9,.72),WD,.10,loc=(0,.05,z)); rope((-4.1,-.52,z-.40*(1 if z>0 else -1)),(4.1,-.52,z-.40*(1 if z>0 else -1)))
for x in (-4.28,4.28): box((.72,.9,5.6),WV,.10,loc=(x,.05,0)); rope((x-.40*(1 if x>0 else -1),-.52,-2.2),(x-.40*(1 if x>0 else -1),-.52,2.2))
for x in (-4.28,4.28):
    for z in (-2.6,2.6): box((.92,1.05,.92),OG,.12,loc=(x,.02,z)); ball(.17,GOLD,24,loc=(x,-.54,z),scale=(1,.5,1)); [ball(.05,GOLD,12,loc=(x+a*.33,-.51,z+b*.33)) for a in (-1,1) for b in (-1,1)]
box((8.6,3,5.6),DW,.1,loc=(0,3.0,0))
plate([(-3.5,.52),(-2.9,.68),(2.9,.62),(3.45,.70),(3.2,.05),(3.5,-.58),(2.4,-.52),(-3.1,-.64),(-3.55,-.50),(-3.3,.0)],WL,.12,.05,loc=(0,-.2,3.62)); text('PIRATE COVE',mat('tgold','#ffbe3a',.25,1,emit=.38,ecol='#ff9d1a'),1.02,'Luminari.ttf',.09,.035,1.02,loc=(0,-.50,3.60)); text('PIRATE COVE',BLK,1.02,'Luminari.ttf',.05,.08,1.02,loc=(.02,-.38,3.57)); [ball(.10,IRON,20,loc=(x,-.36,3.62),scale=(1,.5,1)) for x in (-3.15,3.12)]
put(S['s'],(-4.28,-.15,3.42),(0,0,-14),1.05); put(S['a'],(4.28,-.15,3.45),(0,0,0),.95)
B=(5.95,-1.3,-1.55); cyl(1.0,.4,WL,.12,loc=B,rot=(90,0,0)); torus(.93,.12,GOLD,loc=(B[0],B[1]-.2,B[2]),rot=(90,0,0)); [ball(.05,IRON,12,loc=(B[0]+.93*math.cos(a*.785),B[1]-.32,B[2]+.93*math.sin(a*.785))) for a in range(8)]; ball(.80,RED,64,loc=(B[0],B[1]-.14,B[2]),scale=(1,.42,1)); arrows(CREAM,.62,.042,loc=(B[0]-.13,B[1]-.45,B[2]+.04)); text('SPIN',CREAM,.44,'Futura.ttc',depth=.03,bev=.006,sp=1.08,loc=(B[0]-.17,B[1]-.54,B[2]+.05))
# treasure heaped on the sand
def heap(x,y): return -3.55+1.25*math.exp(-((x+5.6)**2/4+(y-.8)**2/4))+1.0*math.exp(-((x-4.6)**2/5+(y-1.0)**2/3))+.25*math.exp(-(y+1)**2/6)
sand=mat('sand','#e8b878',.85,bump=(14,.35)); bm=bmesh.new(); n=90; V=[[bm.verts.new((-30+60*i/n,-7+17*j/40,heap(-30+60*i/n,-7+17*j/40)-.10+.05*math.sin(i*1.7)*math.sin(j*1.3))) for i in range(n+1)] for j in range(41)]
for j in range(40):
    for i in range(n): bm.faces.new((V[j][i],V[j][i+1],V[j+1][i+1],V[j+1][i]))
fin(bm,sand,ang=180)
random.seed(5)
for i in range(2300):
    c=random.choice((-5.6,4.6,0)); x=random.gauss(c,1.9 if c else 3); y=random.gauss(.0,1.5)
    if y<-4.2 or y>4: continue
    put(COIN,(x,y,heap(x,y)+random.uniform(-.05,.10)),(random.gauss(0,24),random.gauss(0,24),random.random()*360),random.uniform(.9,1.2))
GG=[group('gg%d'%i,(lambda m:lambda:lathe([(.001,-.5),(.5,.16),(.5,.21),(.33,.40)],m,8,smooth=False))(m)) for i,m in enumerate((RUBY,EMER,SAPH))]
for i in range(34): x=random.choice((-5.4,4.4,-1,1.5))+random.gauss(0,1.3); y=random.uniform(-3,.5); put(random.choice(GG),(x,y,heap(x,y)+.12),(random.uniform(20,110),random.uniform(-40,40),random.random()*360),random.uniform(.32,.55))
put(S['t'],(-6.2,.1,-1.75),(0,0,22),2.1); put(S['c'],(-4.4,-2.6,-2.75),(-25,0,14),.9); put(S['b'],(4.1,-2.3,-2.65),(0,0,0),.8)
def barrel():
    lathe([(.52,-.8),(.66,-.35),(.70,0),(.66,.35),(.52,.8)],WV,40); [torus(r,.045,IRON,loc=(0,0,z)) for z,r in ((-.62,.59),(-.25,.68),(.25,.68),(.62,.59))]
BR=group('barrel',barrel); put(BR,(6.7,3.2,-1.9),scale=1.25); put(BR,(8.6,2.6,-2.3),(0,0,30),1.1); put(BR,(-8.6,2.8,-2.1),(0,0,30),1.2)
# lagoon, palms, islands and the ship at anchor
sea=mat('sea','#0a7f92',.12,coat=.5,bump=(1.1,.5)); box((240,200,.1),sea,0,loc=(0,106,-3.7))
leaf=mat('leaf','#2f9a3a',.45,coat=.3,sss=.1); rock=mat('rock','#5b4a66',.9,bump=(3,.6)); green=mat('green','#3f7d3c',.8,bump=(4,.8))
def palm():
    pts=[(.9*(t/14)**2,0,t*.5) for t in range(15)]; tube(pts,.20,WV,taper=lambda t:1.25-.6*t); [torus(.21-.006*i,.03,DW,24,8,loc=pts[i]) for i in range(1,14)]
    for k in range(9):
        a=k*.698+.2; d=Vector((math.cos(a),math.sin(a),0)); bm=bmesh.new(); rows=[]
        for i in range(15):
            t=i/14; c=Vector((.9,0,7.0))+d*2.7*t+Vector((0,0,.75*math.sin(t*2.1)-1.75*t*t)); w=.42*math.sin(math.pi*min(t*1.05+.06,1))*(1 if i%2 else .62); s=Vector((-d.y,d.x,0)); rows.append([bm.verts.new(c+s*w-Vector((0,0,.16*w/.42))),bm.verts.new(c),bm.verts.new(c-s*w-Vector((0,0,.16*w/.42)))])
        for i in range(14):
            for j in (0,1): bm.faces.new((rows[i][j],rows[i][j+1],rows[i+1][j+1],rows[i+1][j]))
        fin(bm,leaf,ang=180)
    [ball(.19,DW,20,loc=(.9+.2*math.cos(i*2.1),.2*math.sin(i*2.1),6.85)) for i in range(3)]
PM=group('palm',palm)
for x,y,r,s in ((-10.6,6,(0,0,0),1.25),(-8.4,9,(0,0,30),1.05),(10.6,7,(0,0,180),1.25),(13.5,13,(0,0,150),1.0)): put(PM,(x,y,-3.6),r,s)
for x,y,s in ((-34,75,9),(30,85,11),(46,70,7),(-52,90,10)): ball(s,green,40,loc=(x,y,-4),scale=(1.5,1,.75)); ball(s*.6,rock,30,loc=(x+s*.7,y-2,-4),scale=(1.3,1,.7))
def ship():
    lathe([(.001,-1.2),(1.0,-1.0),(1.5,-.2),(1.6,.6),(1.45,.62),(1.3,.2)],DW,48,scale=(2.6,1,1)); box((1.9,2.2,1.5),WL,.1,loc=(-3.2,0,1.1)); box((8,.1,.18),GOLD,.03,loc=(0,-1.55,.45)); sail=mat('sail','#fff0d6',.8,sss=.2,emit=.12)
    for x,h in ((-2,6.2),(.6,7.4),(2.9,5.8)):
        cyl(.12,h,WV,.03,loc=(x,0,h/2))
        for z,w,q in ((h*.34,1.45,1.7),(h*.62,1.2,1.4),(h*.85,.85,1.0)):
            bm=bmesh.new(); g=[[bm.verts.new((x+(i/8-.5)*2*w,-.25-.55*math.sin(math.pi*i/8)*math.sin(math.pi*(.15+.8*j/8)),z+(j/8-.5)*q)) for i in range(9)] for j in range(9)]
            for j in range(8):
                for i in range(8): bm.faces.new((g[j][i],g[j][i+1],g[j+1][i+1],g[j+1][i]))
            fin(bm,sail,ang=180); cyl(.06,2.1*w,DW,.02,loc=(x,-.15,z+q/2),rot=(0,90,0))
        plate([(0,0),(.9,-.2),(0,-.45)],BLK,.01,.01,loc=(x,0,h+.1))
SH=group('ship',ship); put(SH,(17.6,40,-2.9),(0,0,12),1.45)
sun=mat('sun','#ffd27a',.5,emit=5); ball(5.5,sun,48,loc=(-60,150,14)); cl=mat('cl','#ffc9a0',.9,emit=.35,ecol='#ff9a70')
for x,z,s in ((-34,24,2.6),(26,28,3.2),(-2,33,2.4),(52,20,3),(-60,17,3)):
    for i in range(8): ball(random.uniform(.8,1.4)*s,cl,24,loc=(x+(i-3.5)*1.1*s,130,z+random.uniform(-.2,.5)*s),scale=(1.3,1,.62))
sky([(0,'#1a5a78'),(.355,'#ffb36b'),(.46,'#ff8a6a'),(.68,'#8a5fb8'),(1,'#2a3f8f')],.85)
area((-8,-11,8),5,1900,'#ffe2bd'); area((8,-10,4),6,900,'#b4d8ff'); area((-6,9,8),6,1100,'#ff9a50'); point((0,-2.0,0),45,'#ffc060',.8)
finish('pirate',look=(.12,0,.42),lens=42,expo=.30,view='AgX',contrast='AgX - Medium High Contrast')
