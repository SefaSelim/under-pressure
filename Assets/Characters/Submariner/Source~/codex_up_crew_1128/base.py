import bpy, bmesh, pathlib, math, json, shutil, os
from mathutils import Vector, Matrix
from math import pi,sin,cos
T=pathlib.Path(INPUTS)
D=pathlib.Path(DESTINATION)
SRC=D/'Source~'
SRC.mkdir(exist_ok=True)
SC=bpy.context.scene
for o in list(bpy.data.objects): bpy.data.objects.remove(o,do_unlink=True)
for c in list(bpy.data.collections):bpy.data.collections.remove(c)
for a in list(bpy.data.actions): bpy.data.actions.remove(a)
bpy.data.orphans_purge(do_recursive=True)
bpy.context.preferences.filepaths.save_version=0
SC.unit_settings.system='METRIC';SC.unit_settings.scale_length=1
keys=['Suit','Seam','Canvas','Rubber','Metal','Lens','Red','Mask','Sole','Stitch','Lining']
colors=['888255','665f40','514c32','303435','928966','263334','9a4638','aba588','282924','b6ae85','494946']
rough=[.58,.72,.86,.41,.34,.19,.69,.46,.72,.76,.54]
metal=[.04,.01,.02,.02,.68,.48,.02,.07,.01,.06,.04]
atlas=bpy.data.images.load(str(T/'Character_01.png'))
packed=bpy.data.images.load(str(T/'Character_Surface.png'))
packed.colorspace_settings.name='Non-Color'
packed.alpha_mode='CHANNEL_PACKED'
materials={}
for key,h,r,m in zip(keys,colors,rough,metal):
    mat=bpy.data.materials.new(key)
    mat.diffuse_color=tuple((int(h[i:i+2],16)/255)**2.2 for i in (0,2,4))+(1,)
    mat.use_nodes=True; bs=mat.node_tree.nodes.get('Principled BSDF')
    bs.inputs['Roughness'].default_value=r;bs.inputs['Metallic'].default_value=m
    node=mat.node_tree.nodes.new('ShaderNodeTexImage');node.image=atlas;node.interpolation='Linear'
    mat.node_tree.links.new(node.outputs['Color'],bs.inputs['Base Color']);materials[key]=mat
    surf=mat.node_tree.nodes.new('ShaderNodeTexImage');surf.image=packed
    separate=mat.node_tree.nodes.new('ShaderNodeSeparateColor')
    invert=mat.node_tree.nodes.new('ShaderNodeMath');invert.operation='SUBTRACT';invert.inputs[0].default_value=1
    link=mat.node_tree.links.new;link(surf.outputs['Color'],separate.inputs[0]);link(separate.outputs[0],bs.inputs['Metallic'])
    link(surf.outputs['Alpha'],invert.inputs[1]);link(invert.outputs[0],bs.inputs['Roughness'])
parts=[]
def surface(name,verts,faces,mat,weights):
    me=bpy.data.meshes.new(name);me.from_pydata(list(verts),[],list(faces));me.update()
    if me.validate(verbose=False):me.update()
    # Resolve closed shells before generating surface coordinates.
    bm=bmesh.new();bm.from_mesh(me)
    if len(bm.faces)>3 and all(e.is_manifold for e in bm.edges):
        bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces));bm.to_mesh(me)
    bm.free();me.update()
    obj=bpy.data.objects.new(name,me);bpy.context.scene.collection.objects.link(obj)
    me.materials.append(materials[mat]);obj.parent=ARM
    mod=obj.modifiers.new('Suit deformation','ARMATURE');mod.object=ARM
    if isinstance(weights,str):weights=[{weights:1.}]*len(verts)
    if isinstance(weights,dict):weights=[weights]*len(verts)
    assert len(me.vertices)==len(weights),name
    groups={}
    for i,wt in enumerate(weights):
        if isinstance(wt,str):wt={wt:1}
        ws=sorted([(k,v) for k,v in wt.items() if v>.00001],key=lambda kv:-kv[1])[:4]
        assert ws,name
        total=sum(v for _,v in ws)
        for k,v in ws:
            if k not in groups:
                assert ARM.data.bones.get(k),k
                groups[k]=obj.vertex_groups.new(name=k)
            groups[k].add([i],v/total,'REPLACE')
    ix=keys.index(mat);ox=ix%4;oy=ix//4
    lo=[min(v.co[a] for v in me.vertices) for a in range(3)]
    hi=[max(v.co[a] for v in me.vertices) for a in range(3)]
    mid=[(x+y)/2 for x,y in zip(lo,hi)]
    density=min(1.75,.93/max(.05,max(y-x for x,y in zip(lo,hi))))
    uv=me.uv_layers.new(name='SuitAtlasUV')
    for face in me.polygons:
        n=face.normal;k=max(range(3),key=lambda i:abs(n[i]))
        a,b=[(1,2),(0,2),(0,1)][k]
        for l in face.loop_indices:
            v=me.vertices[me.loops[l].vertex_index].co
            uv.data[l].uv=((ox+.50+(v[a]-mid[a])*density)/4,(oy+.50+(v[b]-mid[b])*density)/4)
        face.use_smooth=(len(face.vertices)<=4 and mat not in ('Red',) and not ('uckle' in name or 'asps' in name))
    parts.append(obj);return obj
