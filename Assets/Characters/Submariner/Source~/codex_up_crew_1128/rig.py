"""Editable metric FK biped and original, in-place, cyclic submariner performances."""
import math
import bpy
from mathutils import Euler, Quaternion, Vector

CREW_FPS = 30
WALK_FRAMES = 22
IDLE_FRAMES = 114

def _segments():
    chain = [
        ('Hips', None, (0,0,.91), (0,0,1.06)),
        ('Spine', 'Hips', (0,0,1.06), (0,0,1.24)),
        ('Chest', 'Spine', (0,0,1.24), (0,0,1.39)),
        ('UpperChest', 'Chest', (0,0,1.39), (0,-.005,1.46)),
        ('Neck', 'UpperChest', (0,-.005,1.46), (0,-.012,1.535)),
        ('Head', 'Neck', (0,-.012,1.535), (0,-.012,1.745)),
    ]
    for prefix, sign in [('Left',1),('Right',-1)]:
        side = [
          ('Shoulder','UpperChest',(.055,0,1.413),(.216,0,1.396)),
          ('UpperArm',prefix+'Shoulder',(.216,0,1.396),(.342,-.005,1.112)),
          ('LowerArm',prefix+'UpperArm',(.342,-.005,1.112),(.421,-.033,.893)),
          ('Hand',prefix+'LowerArm',(.421,-.033,.893),(.45,-.049,.75)),
          ('UpperLeg','Hips',(.109,0,.90),(.126,-.009,.509)),
          ('LowerLeg',prefix+'UpperLeg',(.126,-.009,.509),(.135,.001,.108)),
          ('Foot',prefix+'LowerLeg',(.135,.001,.108),(.135,-.119,.044)),
          ('Toes',prefix+'Foot',(.135,-.119,.044),(.135,-.197,.04)),
        ]
        for name,parent,a,b in side:
            chain.append((prefix+name,parent,(sign*a[0],*a[1:]),(sign*b[0],*b[1:])))
    return chain

def create_rig():
    data=bpy.data.armatures.new('Crew_Skeleton')
    rig=bpy.data.objects.new('CrewRig', data)
    bpy.context.scene.collection.objects.link(rig)
    bpy.context.view_layer.objects.active=rig
    rig.select_set(True)
    bpy.ops.object.mode_set(mode='EDIT')
    for name,parent,start,end in _segments():
        bone=data.edit_bones.new(name)
        bone.head, bone.tail=start,end
        if parent:
            bone.parent=data.edit_bones[parent]
            bone.use_connect=(bone.head-bone.parent.tail).length < .00001
        # Common anterior reference on both sides, including the nearly horizontal shoulders.
        normal=(0,0,1) if name.endswith(('Foot','Toes')) else (0,-1,0)
        bone.align_roll(Vector(normal))
    bpy.ops.object.mode_set(mode='OBJECT')
    rig.show_in_front=True
    data.display_type='OCTAHEDRAL'
    for pb in rig.pose.bones: pb.rotation_mode='QUATERNION'
    return rig

def _angles(pitch=0,roll=0,yaw=0):
    return Euler(tuple(math.radians(a) for a in (pitch,roll,yaw)),'XYZ').to_quaternion()

def _smooth(a,b,v):
    v=max(0.,min(1.,(v-a)/(b-a)))
    return v*v*(3-2*v)

def _ankle(phase):
    # Negative Y is the bow. During the flat-foot interval ankle velocity is exactly
    # +2 m/s so the boot stays over its contact point once gameplay translation is added.
    duty=.53
    stride=2.*WALK_FRAMES/CREW_FPS
    start=-.354
    if phase<duty:
        y=start+stride*phase
        pitch=-9.*(1.-_smooth(0,.10,phase))+19.*_smooth(.33,duty,phase)
        clearance=0.
    else:
        v=(phase-duty)/(1.-duty)
        # Cubic Hermite with matching takeoff/touchdown tangents.
        y0=start+stride*duty
        y=(2*v**3-3*v*v+1)*y0+(-2*v**3+3*v*v)*start+(2*v**3-3*v*v+v)*(1.-duty)*stride
        pitch=19.*(1.-_smooth(0,.62,v))-12.*_smooth(.28,.77,v)+3.*_smooth(.77,1,v)
        clearance=.085*(math.sin(math.pi*v)**1.55)
    ang=math.radians(pitch)
    pivot=-.179 if pitch>0 else .052
    z=.108*math.cos(ang)-pivot*math.sin(ang)+clearance
    # Roll rigid sole about heel/ball on each contact. In mid-swing blend out pivot correction.
    y+=pivot*(1.-math.cos(ang))-.108*math.sin(ang)
    return y,z,pitch

def _leg(orient, bones, rest, name, sign, hip, ankle, foot_pitch):
    a=bones[name+'UpperLeg'].length
    b=bones[name+'LowerLeg'].length
    ray=ankle-hip
    direction=ray.normalized()
    d=min(a+b-.00002,max(abs(a-b)+.00002,ray.length))
    along=(a*a-b*b+d*d)/(2.*d)
    bend=Vector((.07*sign,-1.,0))
    bend=(bend-direction*bend.dot(direction)).normalized()
    knee=hip+direction*along+bend*math.sqrt(max(0.,a*a-along*along))
    achievable=hip+direction*d
    for short, segment in [('UpperLeg',knee-hip),('LowerLeg',achievable-knee)]:
        nm=name+short
        rest_direction=(bones[nm].tail_local-bones[nm].head_local).normalized()
        orient[nm]=rest_direction.rotation_difference(segment.normalized()) @ rest[nm]
    roll=_angles(foot_pitch)
    orient[name+'Foot']=roll @ rest[name+'Foot']
    # The whole sole rolls together; toe bones stay available for later custom work.
    orient[name+'Toes']=roll @ rest[name+'Toes']

def _pose(rig, kind, phase, bones, rest, order, previous):
    W=math.tau*phase
    S,C=math.sin(W),math.cos(W)
    iswalk=kind=='Walk'
    if iswalk:
        hips_delta=Vector((.015*S,-.004*math.sin(2*W),-.061-.014*math.cos(2*W-.48)))
        pel=_angles(1.7,1.8*S,-4.1*C)
        spine=_angles(2.1,.9*S,-1.75*C)
        chest=_angles(2.8+.40*math.sin(2*W),-.55*S,2.65*C)
        upper=_angles(2.65,-1.25*S,4.8*C)
        neck=_angles(1.1,-.75*S,2.5*C)
        head=_angles(.55+.28*math.sin(2*W),-.45*S,1.1*C)
    else:
        # Breathing and a small shift between the feet across 3.8 seconds.
        inhale=.68*S+.32*math.sin(W-.38)
        hips_delta=Vector((.0036*math.sin(W+.31),.0011*C,-.016+.0025*inhale))
        pel=_angles(.45,.48*math.sin(W+.31),.5*C)
        spine=_angles(.80+.36*inhale,-.32*S,.20*C)
        chest=_angles(1.1-.85*inhale,-.45*S,.30*C)
        upper=_angles(.8-1.14*inhale,-.35*S,.48*C)
        neck=_angles(.4+.2*inhale,-.45*S,.95*math.sin(W+.5))
        head=_angles(.35+.25*inhale,-.32*S,2.3*math.sin(W+.60))
    orient={n:q@rest[n] for n,q in [('Hips',pel),('Spine',spine),('Chest',chest),('UpperChest',upper),('Neck',neck),('Head',head)]}
    hip=(bones['Hips'].head_local+hips_delta)
    for side,sgn in [('Left',1),('Right',-1)]:
        ph=(phase+(0 if sgn==1 else .5))%1
        pend=math.cos(math.tau*ph)
        # Upper arm trail at contralateral heel strike, lower arm leads reversals.
        if iswalk:
            arm_swing=14.5*pend-4.2
            fore_swing=17.*math.cos(math.tau*ph-.21)-17.
            clavroll=sgn*(.7+.60*math.cos(2*W))
        else:
            arm_swing=-3.+ 1.15*math.sin(W+.4*sgn)
            fore_swing=-15.5+1.5*math.sin(W+.35*sgn)
            clavroll=sgn*(.85+.72*S)
        orient[side+'Shoulder']=upper @ _angles(0,-clavroll,0) @ rest[side+'Shoulder']
        arm_shapes=[('UpperArm',((.071 if iswalk else .095)*sgn,0,-.294),arm_swing),('LowerArm',((.015 if iswalk else .034)*sgn,0,-.229),fore_swing),('Hand',(.005*sgn,0,-.145),fore_swing*.70)]
        for part,neutral,angle in arm_shapes:
            nm=side+part
            source=(bones[nm].tail_local-bones[nm].head_local).normalized()
            vec=(_angles(angle) @ Vector(neutral)).normalized()
            orient[nm]=source.rotation_difference(vec) @ rest[nm]
        if iswalk:
            y,z,pitch=_ankle(ph)
        else:
            y,z,pitch=.001+.018*sgn,.108,0.
        at=Vector((sgn*.135,y,z))
        h=hip+pel@(bones[side+'UpperLeg'].head_local-bones['Hips'].head_local)
        _leg(orient,bones,rest,side,sgn,h,at,pitch)
    frame=1+round(phase*(WALK_FRAMES if iswalk else IDLE_FRAMES))
    root=rig.pose.bones['Hips']
    root.location=rest['Hips'].inverted()@hips_delta
    root.keyframe_insert(data_path='location',frame=frame,group='Hips')
    for name in order:
        pb=rig.pose.bones[name]
        parent=bones[name].parent
        if parent:
            j=parent.name
            relative=rest[j].inverted()@rest[name]
            q=relative.inverted()@orient[j].inverted()@orient[name]
        else:
            q=rest[name].inverted()@orient[name]
        q.normalize()
        if name in previous and previous[name].dot(q)<0:q.negate()
        previous[name]=q.copy()
        pb.rotation_quaternion=q
        pb.keyframe_insert(data_path='rotation_quaternion',frame=frame,group=name)

def make_actions(armature):
    scene=bpy.context.scene
    scene.render.fps=CREW_FPS
    scene.render.fps_base=1
    anim=armature.animation_data_create()
    bones=armature.data.bones
    order=[r[0] for r in _segments()]
    rest={n:bones[n].matrix_local.to_quaternion() for n in order}
    actions={}
    for name, duration, dt in [('Idle',IDLE_FRAMES,3),('Walk',WALK_FRAMES,1)]:
        action=bpy.data.actions.new(name)
        action.use_fake_user=True
        anim.action=action
        previous={}
        for frame in range(0,duration+1,dt):
            _pose(armature,name,frame/duration,bones,rest,order,previous)
        action.use_frame_range=True
        action.frame_start=1
        action.frame_end=1+duration
        action.use_cyclic=True
        for layer in action.layers:
            for strip in layer.strips:
                for bag in strip.channelbags:
                    for fc in bag.fcurves:
                        for key in fc.keyframe_points:
                            key.interpolation='LINEAR' if name=='Walk' else 'BEZIER'
                            if name=='Idle':key.handle_left_type=key.handle_right_type='AUTO_CLAMPED'
        actions[name]=action
    anim.action=actions['Idle']
    if anim.action.slots:anim.action_slot=anim.action.slots[0]
    scene.frame_start=1;scene.frame_end=1+IDLE_FRAMES
    scene.frame_set(1)
    return actions
