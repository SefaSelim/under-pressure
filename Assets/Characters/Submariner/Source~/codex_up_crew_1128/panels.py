"""Bind the original-reference cloth print to the garment's cut-and-sewn cylindrical panels."""
import bpy
import math
from pathlib import Path

PHOTO_UV='CrewClothPanel'
PHOTO_NAME='CrewClothPanels.png'

def panel_color(material, source_color, source_uv_node=None):
    """Return the composited base-color socket in both source viewport and unified albedo bake."""
    if not material.get("crew_reference_fabric",False):
        return source_color
    nt=material.node_tree
    nodes,links=nt.nodes,nt.links
    if source_uv_node is not None and source_color.node.type=='TEX_IMAGE':
        links.new(source_uv_node.outputs['UV'],source_color.node.inputs['Vector'])
    photo=bpy.data.images.get(PHOTO_NAME)
    if photo is None:
        photo=bpy.data.images.load(str(Path(INPUTS)/PHOTO_NAME),check_existing=True)
    uv=nodes.new('ShaderNodeUVMap');uv.uv_map=PHOTO_UV
    tex=nodes.new('ShaderNodeTexImage');tex.image=photo;tex.interpolation='Linear';tex.extension='EXTEND'
    links.new(uv.outputs['UV'],tex.inputs['Vector'])
    mix=nodes.new('ShaderNodeMixRGB');mix.blend_type='MIX';mix.inputs[0].default_value=.83
    links.new(source_color,mix.inputs[1]);links.new(tex.outputs['Color'],mix.inputs[2])
    return mix.outputs['Color']

def dress_panels():
    png=bpy.data.images.load(str(Path(INPUTS)/PHOTO_NAME),check_existing=True)
    png.pack();png.filepath='//codex_up_crew_1128/'+PHOTO_NAME
    # Keep active/render UV on the original dye and packed metallic/smoothness tile.
    # The reference fabric is addressed by a separate, explicitly named UV field.
    mat=materials['Suit'].copy();mat.name='Suit | Reference-dyed panels';mat['crew_reference_fabric']=True
    nt=mat.node_tree;bs=nt.nodes.get('Principled BSDF')
    source=bs.inputs['Base Color'].links[0].from_socket
    atlas_uv=nt.nodes.new('ShaderNodeUVMap');atlas_uv.uv_map='SuitAtlasUV'
    for n in list(nt.nodes):
        if n.type=='TEX_IMAGE':nt.links.new(atlas_uv.outputs['UV'],n.inputs['Vector'])
    nt.links.new(panel_color(mat,source,atlas_uv),bs.inputs['Base Color'])
    applied=[]
    for obj in parts:
        nm=obj.name
        if 'Gathered_Jacket' in nm:
            segment,cols,lo,hi,start=0,50,.975,1.459,0.
        elif 'Articulated_Sleeve' in nm:
            segment,cols,lo,hi,start=1,42,.878,1.435,0.
        elif 'Trouser_Leg_and_Rise' in nm:
            segment,cols,lo,hi,start=2,43,.234,1.009,-math.pi
        else:continue
        me=obj.data
        # Authoring ring order survives mesh validation and normal calculation.
        assert len(me.vertices)%cols==0,(obj.name,len(me.vertices),cols)
        base=me.uv_layers.get('SuitAtlasUV')
        layer=me.uv_layers.get(PHOTO_UV) or me.uv_layers.new(name=PHOTO_UV)
        zs=[v.co.z for v in me.vertices]
        row_heights=[sum(zs[i:i+cols])/cols for i in range(0,len(zs),cols)]
        ntheta=cols-1 if start else cols
        for poly in me.polygons:
            angles=[]
            for vi in poly.vertices:
                a=start+2*math.pi*(vi%cols)/ntheta
                u=(a/(2*math.pi)+.5)%1.
                if u>.999998:u=0.
                angles.append(u)
            if max(angles)-min(angles)>.5:
                angles=[(u+1 if u<.5 else u) for u in angles]
            for li,u in zip(poly.loop_indices,angles):
                vi=me.loops[li].vertex_index
                zz=row_heights[vi//cols]
                vv=max(0.,min(1.,(zz-lo)/(hi-lo)))
                if 'Right' in nm and segment in (1,2):
                    # The second sleeve uses the same cloth cut mirrored physically,
                    # with a subtle vertical offset to keep localized creases asymmetric.
                    vv=max(0.,min(1.,vv+.032*math.sin(math.pi*vv)))
                uu=(segment+(.004+.992*min(u,1.)))/3.
                layer.data[li].uv=(uu,.003+.994*vv)
        me.uv_layers.active=base;base.active_render=True
        me.materials[0]=mat
        applied.append(nm)
    assert len(applied)==5,applied
    return applied

