def photo_color(mat, original):
    if not mat.get('trim_strength'):return original
    nodes=mat.node_tree.nodes;link=mat.node_tree.links.new
    uv=nodes.new('ShaderNodeUVMap');uv.uv_map='EquipmentPaint'
    tex=nodes.new('ShaderNodeTexImage');tex.image=paint;tex.extension='CLIP';link(uv.outputs[0],tex.inputs[0])
    strength=nodes.new('ShaderNodeMath');strength.operation='MULTIPLY';strength.inputs[1].default_value=mat['trim_strength'];link(tex.outputs['Alpha'],strength.inputs[0])
    mix=nodes.new('ShaderNodeMixRGB');link(strength.outputs[0],mix.inputs[0]);link(original,mix.inputs[1]);link(tex.outputs['Color'],mix.inputs[2]);return mix.outputs[0]
def paint_equipment():
    global paint
    paint=bpy.data.images.load(str(T/'RespiratorPanels.png'));paint.pack();paint.filepath='//codex_up_crew_1128/RespiratorPanels.png'
    cache={}
    for obj in parts:
        n=obj.name;src=obj.data.materials[0]
        if n.startswith('Respirator_Moulded') or 'OrbitalCup' in n:cell=1
        elif n.startswith('Hood_') and src.name=='Suit':cell=0
        elif 'boot foot and gaiter' in n:cell=2
        else:continue
        k=(cell,src.name)
        if k not in cache:
            m=src.copy();m.name=src.name+'_Mapped_'+str(cell);m['trim_strength']=(.93,.94,.92)[cell]
            bs=m.node_tree.nodes.get('Principled BSDF');orig=bs.inputs['Base Color'].links[0].from_socket;co=photo_color(m,orig);m.node_tree.links.new(co,bs.inputs['Base Color']);cache[k]=m
        obj.data.materials[0]=cache[k]
        me=obj.data;orig=me.uv_layers.active;layer=me.uv_layers.new(name='EquipmentPaint')
        for poly in me.polygons:
            for i in poly.loop_indices:
                x,y,z=me.vertices[me.loops[i].vertex_index].co
                if cell in (0,1):
                    px=462+x*(595 if cell==0 else 665);py=(106+(1.769-z)*650) if cell==0 else 196-(z-1.6396)*675
                    u=(px-377)/167;v=(329-py)/231
                    if cell==0 and y>.022:u=.012
                else:
                    side=1 if x>0 else -1
                    u=.50+(x-side*.135)*5.25-.075*min(1,max(0,-y/.18)); v=min(.996,max(.012,(z-.043)/.209*.82+(y+.195)*1.32))
                layer.data[i].uv=((cell+min(.995,max(.005,u)))/3,min(.995,max(.005,v)))
        me.uv_layers.active=orig;orig.active_render=True
