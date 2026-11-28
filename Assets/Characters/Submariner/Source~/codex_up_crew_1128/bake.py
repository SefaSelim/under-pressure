def bake_uniform(skin):
    import numpy as np
    from mathutils.bvhtree import BVHTree
    me=skin.data
    # Ground local values in the assembled surfaces: deep stitching, overlapping cloth, collar shadow.
    tree=BVHTree.FromPolygons([v.co for v in me.vertices],[p.vertices[:] for p in me.polygons])
    shade=me.color_attributes.new(name='TailoringShade',type='FLOAT_COLOR',domain='POINT')
    count=16
    hemi=[(math.cos(i*2.39996)*math.sqrt(1-h*h),math.sin(i*2.39996)*math.sqrt(1-h*h),h) for i in range(count) for h in [(i+.5)/count]]
    for v in me.vertices:
        n=v.normal.normalized()
        if n.length<.2:n=Vector((0,0,1))
        u=n.cross(Vector((0,1,0)))
        if u.length<.02:u=n.cross(Vector((1,0,0)))
        u.normalize();b=n.cross(u);oc=0
        for x,y,z in hemi:
            _,_,fid,dist=tree.ray_cast(v.co+n*.0018,u*x+b*y+n*z,.105)
            if fid is not None:oc+=(1-dist/.105)**1.35
        g=max(.40,1-.68*oc/count)
        shade.data[v.index].color=(g,g,g,1)
    old=me.uv_layers['SuitAtlasUV'];old.name='TextileSource';new=me.uv_layers.new(name='UniformUV');new.active_render=True
    me.uv_layers.active=new
    bpy.ops.object.select_all(action='DESELECT');skin.select_set(True);bpy.context.view_layer.objects.active=skin
    bpy.ops.object.mode_set(mode='EDIT');bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.smart_project(angle_limit=math.radians(67),island_margin=.004,area_weight=.5)
    bpy.ops.object.mode_set(mode='OBJECT')
    SC.cycles.samples=1
    rough_map=bpy.data.images.load(str(T/'Character_Surface.png'));rough_map.colorspace_settings.name='Non-Color';rough_map.alpha_mode='CHANNEL_PACKED'
    for mode in ('albedo','packed'):
        im=bpy.data.images.new('Worn_'+mode,2048,2048,alpha=True)
        if mode=='packed':im.colorspace_settings.name='Non-Color';im.alpha_mode='CHANNEL_PACKED'
        for mat in me.materials:
            nt=mat.node_tree;nodes=nt.nodes;links=nt.links
            inp=nodes.new('ShaderNodeUVMap');inp.uv_map='TextileSource'
            src=nodes.new('ShaderNodeTexImage');src.image=atlas if mode=='albedo' else rough_map
            links.new(inp.outputs[0],src.inputs['Vector'])
            em=nodes.new('ShaderNodeEmission')
            if mode=='albedo':
                vc=nodes.new('ShaderNodeVertexColor');vc.layer_name='TailoringShade'
                mix=nodes.new('ShaderNodeMixRGB');mix.blend_type='MULTIPLY';mix.inputs[0].default_value=1
                links.new(photo_color(mat,panel_color(mat,src.outputs['Color'],inp)),mix.inputs[1]);links.new(vc.outputs['Color'],mix.inputs[2]);links.new(mix.outputs[0],em.inputs[0])
            else:
                sep=nodes.new('ShaderNodeSeparateColor');links.new(src.outputs['Color'],sep.inputs[0]);com=nodes.new('ShaderNodeCombineColor')
                links.new(sep.outputs[0],com.inputs[0]);links.new(src.outputs['Alpha'],com.inputs[1]);links.new(com.outputs[0],em.inputs[0])
            links.new(em.outputs[0],nodes.get('Material Output').inputs['Surface'])
            out=nodes.new('ShaderNodeTexImage');out.image=im;nodes.active=out
        bpy.ops.object.bake(type='EMIT',margin=8,use_clear=True,uv_layer='UniformUV')
        if mode=='packed':
            buf=np.empty(2048*2048*4,dtype=np.float32);im.pixels.foreach_get(buf);pixels=buf.reshape((-1,4));pixels[:,3]=pixels[:,1];pixels[:,1:3]=0;im.pixels.foreach_set(buf)
        im.filepath_raw=str(D/('Character_01.png' if mode=='albedo' else 'Character_Surface.png'));im.file_format='PNG';im.save()
    for name in [layer.name for layer in me.uv_layers if layer.name!='UniformUV']:me.uv_layers.remove(me.uv_layers[name])
    me.color_attributes.remove(shade)
