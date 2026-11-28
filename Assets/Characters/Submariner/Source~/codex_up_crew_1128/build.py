ARM=create_rig()
make_cloth();make_gear();make_head();finish_gear();dress_panels();paint_equipment()
acts=make_actions(ARM)
def bind(a):
    ARM.animation_data.action=a
    if a and a.slots: ARM.animation_data.action_slot=a.slots[0]
    if not a:
        for b in ARM.pose.bones:b.matrix_basis=Matrix.Identity(4)
    bpy.context.view_layer.update()
def shade(name,loc,target,power,size,color):
    l=bpy.data.lights.new(name,'AREA');l.energy=power;l.shape='DISK';l.size=size;l.color=color
    o=bpy.data.objects.new(name,l);studio.objects.link(o);o.location=loc;o.rotation_euler=(Vector(target)-o.location).to_track_quat('-Z','Y').to_euler()
def mkcam(name,pos,look,d):
    c=bpy.data.cameras.new(name);c.type='ORTHO';c.ortho_scale=d;c.clip_start=.025
    o=bpy.data.objects.new(name,c);studio.objects.link(o);o.location=pos;o.rotation_euler=(Vector(look)-o.location).to_track_quat('-Z','Y').to_euler();return o
# Editable modelling groups remain independent in the source file.
for nm,obs in [('01 • Tailored suit',[o for o in parts if o.name.startswith('Suit_')]),('02 • Head and respirator',[o for o in parts if any(k in o.name.lower() for k in ('hood','mask','lens','ocular','respirator','hose','collar','snout','optic','port','visor'))])]:
    col=bpy.data.collections.new(nm);SC.collection.children.link(col)
    for o in obs:
        for c in list(o.users_collection):c.objects.unlink(o)
        col.objects.link(o)
col=bpy.data.collections.new('03 • Equipment');SC.collection.children.link(col)
for o in parts:
    if o.name in SC.collection.objects:
        SC.collection.objects.unlink(o);col.objects.link(o)
studio=bpy.data.collections.new('Studio • preview only');SC.collection.children.link(studio)
shade('Broad key',(-2.4,-3.7,3.6),(0,0,1.08),240,2.9,(1,.90,.72))
shade('Fill', (2.5,-2.2,2.4),(0,0,1.2),155,2.1,(.75,.86,1))
shade('Overhead rim',(.1,1.6,3.2),(0,0,.96),295,1.8,(1,.85,.64))
shade('Glass reflection strip',(-.2,-2.9,2.1),(0,0,1.63),22,.44,(.88,.96,1))
mat=bpy.data.materials.new('Studio floor');mat.diffuse_color=(.073,.094,.096,1);mat.use_nodes=True
mat.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=(.073,.094,.096,1)
plane=bpy.data.meshes.new('Cyclorama');plane.from_pydata([(-100,-100,-.014),(100,-100,-.014),(100,100,-.014),(-100,100,-.014)],[],[(0,1,2,3)])
o=bpy.data.objects.new('Preview floor',plane);studio.objects.link(o);plane.materials.append(mat)
cam=mkcam('Portrait',(1.26,-3.86,1.37),(0,0,.90),2.01)
mkcam('Head detail',(.50,-1.48,1.75),(0,-.02,1.51),.57)
mkcam('Rear',(1.15,3.45,1.48),(0,0,.9),2.01)
mkcam('Profile',(3.96,-1.65,1.47),(0,0,.9),2.08)
SC.camera=cam
world=bpy.data.worlds.new('Overcast studio');world.use_nodes=True;world.node_tree.nodes['Background'].inputs[0].default_value=(.23,.28,.29,1);world.node_tree.nodes['Background'].inputs[1].default_value=.45;SC.world=world
SC.render.engine='CYCLES';SC.cycles.samples=20;SC.cycles.use_denoising=True
prefs=bpy.context.preferences.addons['cycles'].preferences
for backend in ('OPTIX','CUDA','HIP'):
    try:
        prefs.compute_device_type=backend;prefs.get_devices()
        if any(d.type==backend for d in prefs.devices):
            for d in prefs.devices:d.use=d.type==backend
            SC.cycles.device='GPU';break
    except Exception:pass
SC.render.resolution_x=680;SC.render.resolution_y=820;SC.render.resolution_percentage=100
for area in bpy.context.screen.areas if bpy.context.screen else []:
    if area.type=='VIEW_3D':
        sp=area.spaces.active;sp.overlay.show_extras=False;sp.overlay.show_floor=False;sp.region_3d.view_rotation=cam.rotation_euler.to_quaternion();sp.region_3d.view_distance=3.2;sp.region_3d.view_location=(0,0,.9);sp.shading.color_type='MATERIAL'
ARM.show_in_front=False;ARM.data.display_type='STICK'
bpy.ops.object.select_all(action='DESELECT');ARM.select_set(True);bpy.context.view_layer.objects.active=ARM
bind(acts['Idle']);SC.frame_set(1)
packed.pack();packed.filepath='//codex_up_crew_1128/Character_Surface.png'
atlas.pack();atlas.filepath='//codex_up_crew_1128/Character_01.png'
bpy.ops.wm.save_as_mainfile(filepath=str(SRC/'Submariner.blend'),compress=True)
# Export a single skin while retaining the separate tailored pieces in the .blend.
bind(None);bpy.ops.object.select_all(action='DESELECT')
for o in parts:o.select_set(True)
bpy.context.view_layer.objects.active=parts[0];bpy.ops.object.join()
skin=bpy.context.object;skin.name='Submariner_Skin';skin.data.name='Submariner_Skin'
bake_uniform(skin)
skin.data.materials.clear();skin.data.materials.append(materials['Suit'])
for face in skin.data.polygons:face.material_index=0
def choose(obs):
    bpy.ops.object.select_all(action='DESELECT')
    for o in obs:o.select_set(True)
    bpy.context.view_layer.objects.active=ARM
def fbx(file,anim):
    bpy.ops.export_scene.fbx(filepath=str(file),use_selection=True,object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',global_scale=1,apply_unit_scale=True,apply_scale_options='FBX_SCALE_UNITS',add_leaf_bones=False,use_armature_deform_only=True,bake_anim=anim,bake_anim_use_all_bones=True,bake_anim_use_nla_strips=False,bake_anim_use_all_actions=False,bake_anim_step=1,bake_anim_simplify_factor=0,mesh_smooth_type='FACE',path_mode='STRIP')
choose([skin,ARM]);fbx(D/'Character_01.fbx',False)
for name,path in [('Idle','Idle'),('Walk','Walking')]:
    a=acts[name];bind(a);SC.frame_start=int(a.frame_range[0]);SC.frame_end=int(a.frame_range[1]);SC.frame_set(SC.frame_start)
    choose([skin,ARM]);fbx(D/'Animations'/('Sailor@'+path+'.fbx'),True)

report={'mesh_vertices':len(skin.data.vertices),'triangles':sum(len(p.vertices)-2 for p in skin.data.polygons),'parts':len(parts),'bones':len(ARM.data.bones),'actions':{k:list(a.frame_range) for k,a in acts.items()}}
(T/'blender_report.json').write_text(json.dumps(report))
