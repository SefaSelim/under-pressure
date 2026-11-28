def finish_gear():
    from mathutils.bvhtree import BVHTree
    from mathutils import Vector
    from math import pi,cos,sin
    sleeves=[o for o in parts if 'Sleeve' in o.name and 'Left' in o.name and len(o.data.vertices)>100]
    if sleeves:
        src=max(sleeves,key=lambda o:len(o.data.vertices));me=src.data
        tree=BVHTree.FromPolygons([v.co for v in me.vertices],[p.vertices[:] for p in me.polygons])
        old=next(o for o in parts if 'five point insignia' in o.name)
        parts.remove(old);bpy.data.objects.remove(old,do_unlink=True)
        n=Vector((.80,-.59,.07)).normalized();u=Vector((.59,.8,0)).normalized();up=n.cross(u).normalized()
        center=Vector((.294,-.05,1.32))
        def on(a,b):
            hit,normal,face,ds=tree.ray_cast(center+u*a+up*b+n*.22,-n,.45)
            if hit is None:raise ValueError('Insignia missed sleeve')
            return hit+normal*.00145
        xy=[(sin(j*pi/5)*(.041 if j%2==0 else .018),cos(j*pi/5)*(.041 if j%2==0 else .018)) for j in range(10)]
        # Small projected triangles cling to a convex sleeve through motion.
        vs=[];fs=[]
        for i in range(10):
            a,b=xy[i],xy[(i+1)%10];grid={}
            for j in range(7):
                for k in range(7-j):
                    grid[j,k]=len(vs);vs.append(on((j*a[0]+k*b[0])/6,(j*a[1]+k*b[1])/6))
            for j in range(6):
                for k in range(6-j):
                    fs.append((grid[j,k],grid[j,k+1],grid[j+1,k]))
                    if j+k<5:fs.append((grid[j+1,k],grid[j,k+1],grid[j+1,k+1]))
        surface('Sewn sleeve star',vs,fs,'Red','LeftUpperArm')
    def welt(name,pts,r,mat,w):
        vs=[];fs=[];n=7
        for i,p in enumerate(pts):
            v=(Vector(pts[min(i+1,len(pts)-1)])-Vector(pts[max(i-1,0)])).normalized()
            u=v.cross(Vector((0,0,1)))
            if u.length<.01:u=v.cross(Vector((1,0,0)))
            u.normalize();b=v.cross(u)
            vs.extend(Vector(p)+r*(u*cos(2*pi*j/n)+b*sin(2*pi*j/n)) for j in range(n))
        for i in range(len(pts)-1):
            for j in range(n):fs.append((i*n+j,i*n+(j+1)%n,(i+1)*n+(j+1)%n,(i+1)*n+j))
        surface(name,vs,fs,mat,w)
    for s,side in [(1,'Left'),(-1,'Right')]:
        x=s*.135
        # Galosh toe-to-instep seam, heel stay, two strips of moulded gaiter tape.
        welt(side+' rubber vamp seam',[(x+i*.009,-.123+abs(i)*.0018,.109-.00185*i*i) for i in range(-5,6)],.002,'Lining',side+'Foot')
        for z in (.172,.196):
            welt(side+' ankle binding',[(x+.051*cos(k*pi/12),.003+.061*sin(k*pi/12),z+.009*cos(k*pi/12+.5)) for k in range(25)],.0044,'Lining',side+'LowerLeg')
        for j in (-1,1):
            welt(side+' heel reinforced edge',[(x+j*.041,.060,.047),(x+j*.039,.065,.084),(x+j*.034,.057,.122),(x+j*.027,.056,.156)],.0024,'Lining',side+'Foot')
    # Turn the hand from edge-on at the wrist to a relaxed three-quarter palm.
    for obj in parts:
        if 'glove' not in obj.name.lower():continue
        side=1 if obj.name.startswith('Left') else -1
        pivot=Vector((side*.432,-.036,.870))
        for vertex in obj.data.vertices:
            rel=vertex.co-pivot
            blend=max(0.,min(1.,-rel.z/.076))
            angle=side*.64*blend*blend*(3-2*blend)
            vertex.co=pivot+Vector((rel.x*cos(angle)-rel.y*sin(angle),rel.x*sin(angle)+rel.y*cos(angle),rel.z))
        obj.data.update()
