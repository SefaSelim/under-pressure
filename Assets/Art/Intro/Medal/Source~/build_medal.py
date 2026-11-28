"""Build the two-sided Project Silent medal in an empty Blender session."""
import bpy, math, pathlib
from mathutils import Vector, Matrix
from math import sin,cos,pi
out=pathlib.Path(__file__).resolve().parent.parent
out.mkdir(exist_ok=True,parents=True)
src=out/'Source~';src.mkdir(exist_ok=True)
bpy.ops.wm.read_homefile(use_empty=True, use_factory_startup=True)
scene=bpy.context.scene
colors={'Pewter':(.32,.30,.25),'Polished':(.67,.65,.52),'Shadow':(.10,.105,.095),'Navy':(.012,.022,.04),'Brass':(.53,.32,.104),'DarkBrass':(.20,.125,.06),'Ink':(.035,.044,.047)}
materials={}
for key,color in colors.items():
    m=bpy.data.materials.new('Medal_'+key);m.diffuse_color=(*color,1);m.use_nodes=True
    bs=m.node_tree.nodes.get('Principled BSDF');bs.inputs['Base Color'].default_value=(*color,1);bs.inputs['Metallic'].default_value=.25 if key=='Navy' else .85;bs.inputs['Roughness'].default_value=.32
    materials[key]=m
def mesh(name,v,f,mat,smooth=False):
    me=bpy.data.meshes.new(name);me.from_pydata(v,[],f);me.update()
    o=bpy.data.objects.new(name,me);scene.collection.objects.link(o);me.materials.append(materials[mat])
    if smooth:
        for face in me.polygons:face.use_smooth=True
    return o
def revolve(name,profile,mat,n=160,flute=0):
    vs=[];fs=[]
    for r,z in profile:
        for i in range(n):
            a=2*pi*i/n;rr=r-flute*(i%2);vs.append((rr*cos(a),rr*sin(a),z))
    for k in range(len(profile)-1):
        for j in range(n):
            a=k*n+j;b=k*n+(j+1)%n;fs.append((a,b,b+n,a+n))
    fs.extend((tuple(reversed(range(n))),tuple(range(len(vs)-n,len(vs)))))
    return mesh(name,vs,fs,mat,not flute)
def ring(name,r,w,z,h,mat):
    # Annular die profile: no broad cap across the enamel.
    vs=[];fs=[];n=160
    for rr,zz in ((r+w,z),(r+w*.68,z+h*.8),(r,z+h),(r-w*.68,z+h*.8),(r-w,z)):
        vs +=[(rr*cos(i*2*pi/n),rr*sin(i*2*pi/n),zz) for i in range(n)]
    for k in range(4):
        for j in range(n):
            a=k*n+j;b=k*n+(j+1)%n;fs.append((a,b,b+n,a+n))
    return mesh(name,vs,fs,mat,True)
def plaque(name,xy,z,h,mat,bevel=.003):
    n=len(xy);vs=[(x,y,hh) for hh in (z,z+h) for x,y in xy]
    o=mesh(name,vs,[tuple(reversed(range(n))),tuple(range(n,2*n))]+[(j,(j+1)%n,(j+1)%n+n,j+n) for j in range(n)],mat)
    if bevel:
        b=o.modifiers.new('Rolled die edge','BEVEL');b.width=bevel;b.segments=2
        o.modifiers.new('Weighted corners','WEIGHTED_NORMAL')
    return o
def stroke(name,pts,r,mat):
    c=bpy.data.curves.new(name,'CURVE');c.dimensions='3D';c.bevel_depth=r;c.bevel_resolution=2;c.resolution_u=1
    s=c.splines.new('POLY');s.points.add(len(pts)-1)
    for a,v in zip(s.points,pts):a.co=(*v,1)
    o=bpy.data.objects.new(name,c);scene.collection.objects.link(o);c.materials.append(materials[mat]);return o
def textobj(name,body,x,y,z,size,mat,angle=0):
    c=bpy.data.curves.new(name,'FONT');c.body=body;c.size=size;c.align_x='CENTER';c.align_y='CENTER';c.extrude=.0028;c.bevel_depth=.0009;c.bevel_resolution=1;c.resolution_u=4
    o=bpy.data.objects.new(name,c);scene.collection.objects.link(o);o.location=(x,y,z);o.rotation_euler.z=angle;c.materials.append(materials[mat]);return o
def arc(label,rad,start,end,size):
    for i,ch in enumerate(label):
        if ch==' ':continue
        a=math.radians(start+(end-start)*i/(len(label)-1))
        textobj('Die lettering '+ch,ch,rad*sin(a),rad*cos(a),.057,size,'Polished',-a+(pi if start>end else 0))
def oval(name,x,y,z,rx,ry,rz,mat):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=20,ring_count=10,location=(x,y,z))
    o=bpy.context.object;o.name=name;o.scale=(rx,ry,rz);o.data.materials.append(materials[mat])
    for f in o.data.polygons:f.use_smooth=True
    return o
def sides():
    ring('Protective lip',.975,.022,.039,.018,'Polished');ring('Rim shadow groove',.945,.009,.043,.006,'Shadow')
    ring('Inner wire',.759,.012,.048,.008,'Polished');ring('Beaded inner channel',.735,.005,.047,.004,'DarkBrass')
    for i in range(120):
        a=2*pi*i/120;stroke('Reeded border',[(.926*cos(a),.926*sin(a),.049),(.937*cos(a+.002),.937*sin(a+.002),.05)],.0022,'Pewter')
def disk(name,r,z,mat):
    return revolve(name,[(r-.01,z-.006),(r,z-.003),(r-.004,z)],mat)
revolve('Fluted nickel blank',[(.973,-.043),(.996,-.041),(1,-.033),(1,.033),(.996,.041),(.973,.043)],'Pewter',640,.012)
sides();disk('Obverse blue enamel',.749,.049,'Navy');arc('UNITED STATES NAVY',.844,-69,69,.094);arc('SILENT SONAR PROGRAM',.848,251,109,.082)
for s in (-1,1):oval('Mint stop',s*.849,0,.055,.023,.023,.013,'Brass')
# Long tapered hull with an elliptical cross section in relief.
profile=[(-.516,.012),(-.485,.032),(-.40,.053),(-.29,.066),(-.08,.073),(.19,.072),(.31,.061),(.37,.038),(.395,.007)]
vs=[];fs=[];n=24
for x,r in profile:
    vs.extend((x,r*cos(i*2*pi/n),.056+r*.49*sin(i*2*pi/n)) for i in range(n))
for k in range(len(profile)-1):
    for i in range(n):
        a=k*n+i;b=k*n+(i+1)%n;fs.append((a,b,b+n,a+n))
mesh('Tapered pressure hull',vs,fs,'Polished',True)
plaque('Sail',[(-.10,.048),(.022,.052),(.003,.157),(-.065,.157)],.052,.039,'Pewter')
for x in (-.043,-.014):stroke('Retractable mast',[(x,.145,.066),(x,.203,.066)],.005,'Polished')
plaque('Stern planes',[(-.44,-.013),(-.505,-.092),(-.54,-.089),(-.507,.004),(-.541,.086),(-.514,.084),(-.436,.022)],.052,.019,'Pewter')
for j in range(3):
    r=.086+j*.047
    for lo,hi in ((-.7,-.16),(.01,.7)):
        stroke('Interrupted acoustic wave',[(.414+r*cos(a),r*sin(a),.059) for a in [lo+(hi-lo)*k/10 for k in range(11)]],.009-j*.001,'Polished')
plaque('Command star',[(r*sin(-i*pi/5),.452+r*cos(i*pi/5)) for i in range(10) for r in [.089 if i%2==0 else .038]],.051,.023,'Brass')
for s in (-1,1):
    pts=[(s*.61*sin(t),-.60+.38*(1-cos(t)),.058) for t in [k*1.27/35 for k in range(36)]]
    stroke('Laurel stem',pts,.009,'DarkBrass')
    for j in range(1,8):
        t=.12+j*.142;x=s*.61*sin(t);y=-.60+.38*(1-cos(t))
        for sign in (-1,1):
            dx=s*(.092 if sign<0 else .036)*cos(t)-s*.040*sin(t);dy=.095*sin(t)+sign*.054*cos(t)
            verts=[(x,y,.058),(x+dx*.45-dy*.19,y+dy*.45+dx*.19,.063),(x+dx,y+dy,.060),(x+dx*.45+dy*.19,y+dy*.45-dx*.19,.063),(x+dx*.48,y+dy*.48,.080)]
            mesh('Faceted laurel leaf',verts,[(0,1,4),(1,2,4),(2,3,4),(3,0,4)],'Brass')
# Fine tooling is subordinate to the device when the coin is seen at screen size.
for j in range(12):
    for sign in (-1, 1):
        a=pi/2+sign*(.12+.068*j)
        radius=.680
        stroke('Upper azimuth tick',[(r*cos(a),r*sin(a),.052) for r in (radius-(.023 if j%3==0 else .012),radius)],.0022,'DarkBrass')
for x,r in [(-.34,.06),(-.235,.066),(.135,.072),(.285,.064)]:
    stroke('Pressure hull seam',[(x,r*cos(t),.056+(r*.49+.0014)*sin(t)) for t in [pi*.18+pi*.64*k/16 for k in range(17)]],.0024,'Shadow')
stroke('Raised deck casing',[(-.41,.034,.076),(-.25,.053,.082),(.215,.056,.08),(.30,.042,.076)],.007,'Pewter')
for j in range(6):
    x=-.221+j*.068
    oval('Flood port',x,-.009,.087 if j<2 else .091,.012,.004,.0025,'Shadow')
for j in range(4):oval('Sail window',-.067+j*.017,.119,.093,.005,.007,.003,'Shadow')
plaque('Bow diving plane',[(.206,.013),(.284,-.011),(.268,-.024),(.191,-.002)],.088,.008,'Pewter',.002)
for sgn in (-1,1):
    for j in range(3):
        y=-.29+j*.025
        stroke('Serial fluting',[(sgn*.12,y,.053),(sgn*(.17+.018*j),y,.053)],.0025,'DarkBrass')
textobj('Die number','0417-S',0,-.265,.055,.046,'Pewter')
# Rosette facets give the star a five-sided moving highlight.
vs=[(r*sin(-k*pi/5),.452+r*cos(k*pi/5),.077) for k in range(10) for r in [.088 if k%2==0 else .037]]+[(0,.452,.104)]
mesh('Faceted command star',vs,[(k,(k+1)%10,10) for k in range(10)],'Brass')
before=set(scene.objects)
sides();disk('Reverse antiqued field',.75,.045,'Shadow')
arc('NAVAL ACOUSTICS DIVISION',.847,-77,77,.073);arc('NORTH ATLANTIC',.847,234,126,.084)
for r in (.214,.345,.492,.676):ring('Machined sonar channel',r,.003,.046,.003,'DarkBrass')
for i in range(72):
    a=2*pi*i/72;r=.636 if i%6==0 else .657
    stroke('Compass graduation',[(r*cos(a),r*sin(a),.051),(.676*cos(a),.676*sin(a),.051)],.0038 if i%6==0 else .002,'Polished')
for j in range(5):
    vs=[];fs=[];n=20;m=10
    for k in range(n+1):
        u=k/n;r=.079+.396*u;ang=j*2*pi/5+.89*u**1.35
        spread=.045+.49*sin(pi*u)**.63
        for l in range(m+1):
            q=l/m;th=ang+spread*(q-.48)*2
            vs.append((r*cos(th),r*sin(th)+.067,.055+.036*(1-u)+.043*sin(pi*u)*sin(pi*q)+.019*(q-.5)*sin(pi*u)))
    for k in range(n):
        for l in range(m):
            a=k*(m+1)+l;fs.append((a,a+m+1,a+m+2,a+1))
    mesh('Swept screw blade',vs,fs,'Brass',True)
oval('Propeller boss',0,.067,.089,.11,.11,.045,'Polished')
plate=plaque('Recessed inscription cartouche',[(-.43,-.56),(-.39,-.62),(.39,-.62),(.43,-.56),(.39,-.493),(-.39,-.493)],.049,.018,'Pewter',.004)
textobj('Incuse inscription floor','PROJECT SILENT',0,-.555,.066,.087,'Ink')
# Cut the type into the plate and leave the oxidized letter floor below the lip.
letter=scene.objects['Incuse inscription floor']
bpy.ops.object.select_all(action='DESELECT');letter.select_set(True);bpy.context.view_layer.objects.active=letter;bpy.ops.object.convert(target='MESH')
cut=letter.copy();cut.data=letter.data.copy();scene.collection.objects.link(cut);cut.location.z+=.001
bo=plate.modifiers.new('Stamped recessed letters','BOOLEAN');bo.object=cut;bo.operation='DIFFERENCE'
bpy.context.view_layer.objects.active=plate;bpy.ops.object.modifier_apply(modifier=bo.name);bpy.data.objects.remove(cut,do_unlink=True);letter.location.z-=.005
back=set(scene.objects)-before
frontFrame=Matrix(((-1,0,0,0),(0,0,1,0),(0,1,0,0),(0,0,0,1)))
for o in scene.objects:
    o.matrix_world=frontFrame@(Matrix.Rotation(pi,4,'Y') if o in back else Matrix.Identity(4))@o.matrix_world
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(src/'ProjectSilent_Medal.blend'),compress=True)
bpy.ops.object.select_all(action='SELECT');bpy.context.view_layer.objects.active=plate
bpy.ops.object.convert(target='MESH');bpy.ops.object.join()
o=bpy.context.object;o.name='ProjectSilent_Medal'
bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
# Planar tooling UV shared by both faces for fine brushed grain.
uv=o.data.uv_layers.active or o.data.uv_layers.new(name='Tooling')
for loop in o.data.loops:
    v=o.data.vertices[loop.vertex_index].co;uv.data[loop.index].uv=((1-v.x)*.5,(v.z+1)*.5)
bpy.ops.export_scene.fbx(filepath=str(out/'ProjectSilent_Medal.fbx'),use_selection=True,apply_unit_scale=True,apply_scale_options='FBX_SCALE_UNITS',axis_forward='-Z',axis_up='Y',bake_anim=False,add_leaf_bones=False)
report={'vertices':len(o.data.vertices),'radius':max(abs(v.co.x) for v in o.data.vertices)}

