"""Renders the far scenery as one picture and the light around the machine as a reflection map."""
import os, sys
HERE=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,HERE); ART=os.path.join(HERE,'../../Assets/_Project/Art/Textures')
SRC=open(HERE+'/pirate_concept.py').read(); exec(SRC[:SRC.index("def coin()")])
far=SRC[SRC.index("# lagoon"):SRC.index("area((-8,-11,8)")]; far='\n'.join(l for l in far.split('\n') if 'put(PM' not in l); exec(far)
area((-6,9,8),6,1100,'#ff9a50')
R=scene.render; R.engine='CYCLES'; C=scene.cycles; C.use_denoising=True; C.use_adaptive_sampling=True; C.adaptive_threshold=.02
p=bpy.context.preferences.addons['cycles'].preferences; p.compute_device_type='METAL'; p.get_devices()
for d in p.devices: d.use=d.type=='METAL'
C.device='GPU'; V=scene.view_settings; V.view_transform='AgX'; V.exposure=.30; V.look='AgX - Medium High Contrast'
pos,look=Vector((-1.9,-17,.9)),Vector((.12,0,.42)); c=bpy.data.cameras.new('c'); c.lens=28; c.clip_end=1000; o=bpy.data.objects.new('c',c); ROOT.objects.link(o); o.location=pos; o.rotation_euler=(look-pos).to_track_quat('-Z','Y').to_euler(); scene.camera=o
R.resolution_x,R.resolution_y=2560,1440; C.samples=48; R.image_settings.file_format='PNG'; R.filepath=ART+'/T_Backdrop.png'
if not os.environ.get('REFLECTIONS_ONLY'): bpy.ops.render.render(write_still=True)
# light cards seen only by the reflections
def card(loc,size,col,k): box((size,.05,size),mat('card'+col,col,.5,emit=k),0,loc=loc,rot=(0,0,math.degrees(math.atan2(-loc[0],loc[1]))))
card((-9,-14,9),7,'#ffe2bd',3.6); card((9,-13,5),5,'#b4d8ff',2.6); card((0,-20,3),8,'#fff0dc',1.5); card((0,9,11),9,'#ff9a50',2.5)
c.type='PANO'; pano=c if hasattr(c,'panorama_type') else c.cycles; pano.panorama_type='EQUIRECTANGULAR'; o.location=(0,-4,.5); o.rotation_euler=(math.radians(90),0,0)
R.resolution_x,R.resolution_y=1024,512; C.samples=64; R.image_settings.file_format='HDR'; R.filepath=ART+'/T_Reflections.hdr'; bpy.ops.render.render(write_still=True); print('RESULT ok')
