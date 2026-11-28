def make_gear():
    from math import sin,cos,pi,copysign
    from mathutils import Vector
    def rings(name,rows,mat,weights,n=24,ex=1,ey=1):
        # rows are z,cx,cy,half width,length forward,length back.
        vs=[]
        for z,x,y,rx,rf,rb in rows:
            for j in range(n):
                a=2*pi*j/n;c,s=cos(a),sin(a)
                vs.append((x+rx*copysign(abs(c)**ex,c),y+(rf if s<0 else rb)*copysign(abs(s)**ey,s),z))
        fs=[tuple(reversed(range(n))),tuple(range(len(vs)-n,len(vs)))]
        fs += [(r*n+i,r*n+(i+1)%n,(r+1)*n+(i+1)%n,(r+1)*n+i) for r in range(len(rows)-1) for i in range(n)]
        wt=[weights(v) for v in vs] if callable(weights) else weights
        return surface(name,vs,fs,mat,wt)
    def block(name,c,size,mat,w,rad=.003):
        import bmesh
        bm=bmesh.new();bmesh.ops.create_cube(bm,size=1)
        for v in bm.verts:
            v.co=Vector(tuple(v.co[k]*size[k] for k in range(3)))
        if rad:bmesh.ops.bevel(bm,geom=list(bm.edges),offset=min(rad,min(size)*.35),segments=2,affect='EDGES')
        bm.verts.ensure_lookup_table();bm.verts.index_update()
        vs=[tuple(v.co+Vector(c)) for v in bm.verts];fs=[[v.index for v in f.verts] for f in bm.faces];bm.free()
        return surface(name,vs,fs,mat,w)
    def tube(name,pts,mat,w,n=10):
        vs=[];fs=[]
        for i,(x,y,z,r) in enumerate(pts):
            a=Vector(pts[max(0,i-1)][:3]);b=Vector(pts[min(i+1,len(pts)-1)][:3])
            direction=(b-a).normalized();u=direction.cross(Vector((0,1,0)))
            if u.length<.05:u=direction.cross(Vector((1,0,0)))
            u.normalize();v=direction.cross(u);ctr=Vector((x,y,z))
            for j in range(n):vs.append(tuple(ctr+r*(u*cos(j*2*pi/n)+v*sin(j*2*pi/n))))
        for i in range(len(pts)-1):
            for j in range(n):fs.append((i*n+j,i*n+(j+1)%n,(i+1)*n+(j+1)%n,(i+1)*n+j))
        fs.extend((tuple(reversed(range(n))),tuple(range(len(vs)-n,len(vs)))))
        return surface(name,vs,fs,mat,[w(v) for v in vs] if callable(w) else w)
    def torsow(v):
        z=v[2]
        if z<1.07:
            t=max(0,min(1,(z-.99)/.08));return {'Hips':1-t,'Spine':t}
        if z<1.22:
            t=min(1,(z-1.07)/.15);return {'Spine':1-t,'Chest':t}
        t=min(1,(z-1.22)/.15);return {'Chest':1-t,'UpperChest':t}
    from mathutils.bvhtree import BVHTree
    jacket=next(o.data for o in parts if 'Gathered_Jacket' in o.name)
    shell=BVHTree.FromPolygons([v.co for v in jacket.vertices],[face.vertices[:] for face in jacket.polygons])
    def snug(x,y,z):
        if abs(y)<.063:return y
        side=1 if y>0 else -1
        target,normal,face,dist=shell.ray_cast(Vector((x,.35*side,z)),Vector((0,-side,0)),.55)
        if target is None:return y
        return y+max(-.045,min(.045,target.y+side*(.003+(.003 if y>.11 and x>0 else 0))-y))
    # Cast each strap vertex onto the garment, including its shoulder cap, and take
    # the local skin weights from that contact. This keeps the top seated in idle.
    shells=[]
    for obj in parts:
        if 'Gathered_Jacket' in obj.name or 'Articulated_Sleeve' in obj.name:
            mesh=obj.data
            shells.append((obj,BVHTree.FromPolygons([v.co for v in mesh.vertices],[p.vertices[:] for p in mesh.polygons])))
    def beltstrap(name,path,mat='Canvas',width=.032):
        rows=[]
        for a,b in zip(path,path[1:]):
            a,b=Vector(a),Vector(b)
            count=max(1,math.ceil((a-b).length/.009))
            rows.extend(a.lerp(b,k/count) for k in range(count))
        rows.append(Vector(path[-1]))
        vs=[];fs=[];weights=[]
        for i,point in enumerate(rows):
            tangent=(rows[min(i+1,len(rows)-1)]-rows[max(i-1,0)]).normalized()
            normal=Vector((1,0,0)).cross(tangent).normalized()
            width_axis=tangent.cross(normal).normalized()
            for k in (-1.,-.88,.88,1.):
                q=point+k*width*.5*width_axis
                hits=[]
                for obj,tree in shells:
                    hit,n,face,dist=tree.ray_cast(q+.16*normal,-normal,.29)
                    if hit is not None:hits.append((dist,hit,n,face,obj))
                if hits:
                    _,h,n,face,obj=min(hits,key=lambda hit:hit[0])
                    indices=obj.data.polygons[face].vertices
                    v=min((obj.data.vertices[j] for j in indices),key=lambda v:(v.co-h).length_squared)
                    w={obj.vertex_groups[g.group].name:g.weight for g in v.groups}
                    height=(.0033 if abs(k)==1 else .0042)+(.003 if name.startswith('Left') and q.y>.075 else 0)
                    pos=h+n*height
                else:pos=q;w=torsow(pos)
                vs.append(tuple(pos));weights.append(w)
        for row in range(len(rows)-1):
            for k in range(3):
                a=4*row+k;fs.append((a,a+1,a+5,a+4))
        surface(name,vs,fs,mat,weights)
    # Web belt follows the pinched waist rather than bridging the flared shirt.
    rings('Woven waist belt',[(.982,0,0,.178,.142,.137),(.986,0,0,.181,.146,.141),(1.018,0,0,.183,.145,.14),(1.022,0,0,.18,.142,.138)],'Canvas',torsow,38,.92,.92)
    for z in (.986,1.019):
        rings('Belt stitched edge',[(z,0,0,.182,.146,.141),(z+.002,0,0,.183,.147,.142)],'Seam',torsow,40)
    for x in (-.029,.029):block('Buckle side',(x,-.151,1.001),(.005,.008,.035),'Metal','Hips',.0016)
    for z in (.983,1.019):block('Buckle crossbar',(0,-.151,z),(.063,.008,.004),'Metal','Hips',.001)
    block('Buckle tongue',(.005,-.155,1.001),(.032,.004,.004),'Metal','Hips')
    for s,side in ((1,'Left'),(-1,'Right')):
        front=[(.158,-.095,1.018),(.162,-.114,1.099),(.166,-.111,1.197),(.169,-.106,1.302),(.169,-.10,1.38),(.159,-.083,1.427),(.155,-.048,1.449),(.154,-.006,1.456),(.153,.046,1.448),(.138,.085,1.434),(.114,.111,1.402),(.068,.142,1.353),(.015,.148,1.303),(-.047,.147,1.249),(-.105,.135,1.181),(-.145,.123,1.115),(-.151,.096,1.017)]
        # Set the web on top of the coat for a legible crossing on the back.
        path=[(s*x,y+(.007 if y>.11 and s>0 else 0),z) for x,y,z in front]
        beltstrap(side+' shoulder harness',path,width=.037)
        for xoff in (-.017,.017):block(side+' adjuster side',(s*.168+xoff,snug(s*.168,-.106,1.325)-.004,1.325),(.0035,.009,.034),'Metal','UpperChest')
        for z in (1.309,1.34,1.32):block(side+' strap keeper',(s*.168,snug(s*.168,-.106,z)-.004,z),(.039,.01,.004),'Metal','UpperChest')
        # Semi-rigid boot. The toe flexes across the ball and the shaft follows the shin.
        cx=s*.135
        def bootw(v):
            if v[2]>.10:
                t=min(1,(v[2]-.10)/.105);return {side+'LowerLeg':t,side+'Foot':1-t}
            t=max(0,min(1,(-v[1]-.095)/.076));return {side+'Foot':1-t,side+'Toes':t}
        def boot_rows(items):
            return [(z,cx+s*off,cy,w,rf,rb) for z,off,cy,w,rf,rb in items]
        rings(side+' treaded sole',boot_rows([(.009,.004,-.036,.054,.153,.10),(.017,.004,-.036,.058,.159,.105),(.04,.004,-.035,.061,.158,.104),(.051,.004,-.036,.059,.154,.101)]),'Sole',bootw,28,.74,.73)
        rings(side+' boot foot and gaiter',boot_rows([(.044,.004,-.035,.057,.153,.10),(.059,.003,-.035,.059,.152,.101),(.079,.003,-.029,.056,.151,.091),(.103,.002,-.014,.051,.140,.078),(.124,0,-.006,.046,.100,.068),(.143,-.001,.002,.046,.065,.063),(.162,-.001,.004,.049,.060,.063),(.182,-.002,.003,.047,.054,.060),(.195,-.001,0,.053,.060,.066),(.204,-.001,.001,.050,.056,.066),(.218,-.001,.001,.054,.059,.064),(.245,-.001,0,.058,.064,.066)]),'Rubber',bootw,26,.88,.82)
        rings(side+' boot cuff rolled welt',[(.223,cx,0,.056,.063,.067),(.23,cx,0,.060,.065,.068),(.248,cx,0,.06,.065,.068),(.252,cx,0,.057,.064,.066)],'Lining',bootw,24)
        for i in range(7):
            yy=-.157+i*.033;wide=.066 if i in (0,6) else .089
            block(side+' boot sole cleat',(cx+s*.003,yy,.008),(wide,.016,.013),'Sole',bootw((cx,yy,.008)),.002)
        # Gauntlets open around the sleeves, with overlap at wrist flexion.
        def handw(v):
            t=max(0,min(1,(v[2]-.859)/.058));return {side+'Hand':1-t,side+'LowerArm':t}
        rings(side+' gauntlet',[(.857,s*.433,-.036,.042,.046,.046),(.877,s*.429,-.033,.047,.047,.049),(.895,s*.421,-.032,.051,.051,.053),(.911,s*.415,-.031,.052,.052,.055),(.922,s*.412,-.029,.060,.059,.061),(.932,s*.409,-.028,.061,.061,.061)],'Rubber',handw,22,.88,.9)
        rings(side+' gauntlet rolled lip',[(.921,s*.412,-.029,.061,.061,.062),(.926,s*.411,-.029,.064,.064,.063),(.935,s*.408,-.028,.062,.062,.063)],'Lining',handw,22)
        # Palms lie against thighs. Four separate tapered fingers fan in the sagittal plane.
        rings(side+' glove palm',[(.791,s*.453,-.037,.021,.044,.039),(.804,s*.451,-.036,.025,.049,.042),(.827,s*.447,-.036,.030,.048,.044),(.85,s*.437,-.037,.033,.040,.042),(.873,s*.432,-.035,.037,.042,.043)],'Rubber',side+'Hand',18,.9,.83)
        for j,(yy,length) in enumerate(((-.066,.078),(-.042,.086),(-.018,.079),(.005,.062))):
            xx=.448+.001*j;zt=.81-.002*j
            tube(side+' glove finger '+str(j+1),[(s*xx,yy,zt,.0143),(s*(xx+.006),yy-.003,zt-.028,.0135),(s*(xx+.006),yy-.006,zt-length*.68,.0115),(s*(xx-.006),yy-.010,zt-length,.009),(s*(xx-.008),yy-.011,zt-length-.003,.006)],'Rubber',side+'Hand',10)
        tube(side+' articulated glove thumb',[(s*.425,-.058,.845,.019),(s*.415,-.078,.831,.018),(s*.409,-.09,.808,.0155),(s*.411,-.092,.789,.011),(s*.414,-.091,.786,.008)],'Rubber',side+'Hand',12)
    # Compact soft pack hangs from the back of the crossed webbing.
    rings('Satchel waxed canvas body',[(.956,0,.165,.095,.055,.047),(.969,0,.177,.115,.061,.059),(1.004,0,.184,.124,.064,.065),(1.171,0,.178,.124,.056,.062),(1.199,0,.168,.108,.046,.056)],'Canvas',torsow,32,.48,.51)
    flap=[(1.114,0,.218,.115,.010,.033),(1.121,0,.219,.122,.012,.034),(1.177,0,.206,.126,.022,.048),(1.205,0,.182,.119,.041,.057),(1.21,0,.167,.113,.046,.06)]
    rings('Satchel storm flap',flap,'Suit',torsow,28,.49,.63)
    for x in (-.073,.073):
        block('Satchel keeper',(x,.251,1.109),(.020,.006,.077),'Canvas','Spine',.001)
        block('Satchel antique brass clasp',(x,.257,1.10),(.025,.007,.012),'Metal','Spine',.001)
    # A stitched five-point insignia follows the forward-facing slope of the left sleeve.
    normal=Vector((.79,-.61,.13)).normalized();a=Vector((.61,.79,0)).normalized();up=normal.cross(a).normalized()
    pos=Vector((.318,-.053,1.318))
    vs=[tuple(pos+normal*.003)]+[tuple(pos+a*(.035 if j%2==0 else .015)*sin(j*pi/5)+up*(.035 if j%2==0 else .015)*cos(j*pi/5)) for j in range(10)]
    surface('Left sleeve red five point insignia',vs,[(0,(j+1)%10+1,j+1) for j in range(10)],'Red','LeftUpperArm')
