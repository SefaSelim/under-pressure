def make_head():
    """Tailored hood, moulded respirator body, optical cells and ribbed hose."""
    import math
    from mathutils import Vector
    from math import sin, cos, pi, exp

    tau = 2*pi
    def ease(t):
        t = min(1., max(0.,t))
        return t*t*(3-2*t)
    def cloth_weight(p):
        z = p[2]
        if z >= 1.543:
            return {"Head":1.0}
        if z > 1.481:
            v = ease((z-1.481)/.062)
            return {"Neck":1-v, "Head":v}
        v=ease((z-1.418)/.063)
        return {"Neck":v, "UpperChest":1-v}
    def emit(name, pts, faces, material, skin):
        points=[tuple(p) for p in pts]
        weights = [skin(p) for p in points] if callable(skin) else skin
        return surface(name, points, faces, material, weights)
    def strips(n,m, reverse=False):
        faces = []
        for j in range(m-1):
            for i in range(n):
                a=j*n+i
                b=j*n+(i+1)%n
                f=(a,b,b+n,a+n)
                faces.append(f[::-1] if reverse else f)
        return faces
    def pipe(name,path,radius,mat,skin,sides=7,closed=False):
        path = [Vector(p) for p in path]
        n=len(path)
        pts=[]
        ref=None
        for j,p in enumerate(path):
            a=path[(j-1)%n] if closed or j else p
            b=path[(j+1)%n] if closed or j<n-1 else p
            d=(b-a).normalized()
            if ref is None:
                ref=Vector((1,0,0)) if abs(d.x)<.8 else Vector((0,1,0))
            u=(ref-d*ref.dot(d)).normalized()
            if u.length_squared<.01:
                u=d.cross(Vector((0,0,1))).normalized()
            v=d.cross(u).normalized()
            rr=radius(j/(n-1)) if callable(radius) else radius
            for k in range(sides):
                ang=tau*k/sides
                pts.append(p+rr*(u*cos(ang)+v*sin(ang)))
            ref=u
        fs=strips(sides,n)
        if closed:
            for k in range(sides):
                l=(k+1)%sides
                fs.append(((n-1)*sides+k,(n-1)*sides+l,l,k))
        else:
            fs.extend([tuple(reversed(range(sides))),tuple(range((n-1)*sides,n*sides))])
        return emit(name,pts,fs,mat,skin)

    # Front perimeter, edge roll, forehead, occiput and nape are one hollow
    # envelope with a genuine oval opening. Its chin is narrower than its brow.
    stages = [
        (.0965,.1080,1.597,-.0830),
        (.0990,.1110,1.597,-.0842),
        (.1042,.1170,1.598,-.0800),
        (.1110,.1270,1.600,-.0680),
        (.1190,.1454,1.605,-.0390),
        (.1240,.1578,1.610,-.0050),
        (.1230,.1570,1.611, .0240),
        (.1170,.1517,1.610, .0520),
        (.1020,.1360,1.609, .0767),
        (.0840,.1140,1.610, .0940),
        (.0580,.0840,1.611, .1070),
        (.0290,.0480,1.612, .1145),
        (.0045,.0080,1.612, .1180)]
    def hoodpos(k,t):
        width,height,zc,y = stages[k]
        s,c=sin(t),cos(t)
        face=max(0,1-k/6.)
        lower=max(0,-s)
        x=width*c*(1-.14*lower+.018*max(0,s))
        z=zc+height*s
        y-=face*(.029*max(0,s)**1.25 + .024*lower**1.35)
        # Shallow folds gather above the neck, strongest on the sides and rear.
        level=ease((k-1)/4.)*(1-ease((k-9)/3.))
        fold=(.0068*sin(28*(s+.43)+2*cos(t)+.79*k)+.0033*sin(16*s-.52*k))
        fold*=exp(-((s+.56)/.31)**2)*level
        x+=fold*c
        z+=fold*s*.68
        y+=max(0,k-5)*.00032*fold/.006
        return Vector((x,y,z))
    N=64
    hood=[hoodpos(k,tau*i/N) for k in range(len(stages)) for i in range(N)]
    hood_faces=strips(N,len(stages),True)
    hood_faces.append(tuple(reversed(range((len(stages)-1)*N,len(stages)*N))))
    emit("Hood_Tailored_Envelope",hood,hood_faces,"Suit",cloth_weight)
    for j,mat,r in ((0,"Lining",.0042),(1,"Canvas",.0039),(2,"Seam",.00165),(3,"Stitch",.00080)):
        pipe("Hood_Aperture_Welt_%02d"%j,[hoodpos(j,tau*k/80) for k in range(80)],r,mat,cloth_weight,7,True)
    # Fitted crown panel follows the skull to the back; no helmet shell.
    def crown_track(side):
        front_t=pi*.5-side*.48
        back_t=-pi*.5+side*.54
        return ([hoodpos(k,front_t) for k in range(2,10)]+
                [hoodpos(10,front_t),hoodpos(11,front_t),hoodpos(12,front_t),
                 hoodpos(11,back_t),hoodpos(10,back_t)]+
                [hoodpos(k,back_t) for k in range(9,4,-1)])
    for side,suf in ((-1,"R"),(1,"L")):
        pipe("Hood_Crown_Fell_"+suf,crown_track(side),.00245,"Seam",cloth_weight)
        thread=[p+Vector((side*.0014,.0009,.0005)) for p in crown_track(side)]
        pipe("Hood_Crown_Topstitch_"+suf,thread,.00075,"Stitch",cloth_weight,5)
    # Rear joining seam sits on the back dome down to the accordion at the nape.
    back=[hoodpos(k,pi*.5) for k in (9,10,11,12)]+[hoodpos(k,-pi*.5) for k in (12,11,10,9,8,7,6)]
    pipe("Hood_CentreBack_Joining",back,.00185,"Seam",cloth_weight)

    # The neck gusset tucks underneath the hood and joins the shoulders.
    collar_layers=[(1.427,.110,.096), (1.439,.118,.105),(1.453,.121,.106),
                   (1.463,.114,.100),(1.474,.118,.102),(1.487,.110,.096),
                   (1.502,.105,.093),(1.521,.094,.084)]
    def collarpos(layer,a):
        z,rx,ry=collar_layers[layer]
        ripple=(.0028*sin(3*a+layer*.7)+.0018*sin(7*a-layer*.27))
        return Vector(((rx+ripple)*cos(a),-.001+(ry+ripple)*sin(a),
                       z+.006*sin(a)+.002*sin(3*a+.4)))
    nc=48
    collar=[collarpos(k,tau*i/nc) for k in range(len(collar_layers)) for i in range(nc)]
    emit("Hood_Folded_Neck_Gusset",collar,strips(nc,len(collar_layers)),"Suit",cloth_weight)
    for k,mat,r in ((1,"Canvas",.0030),(2,"Seam",.0013),(5,"Seam",.0016)):
        pipe("Collar_Bound_Edge_%d"%k,[collarpos(k,tau*i/nc) for i in range(nc)],r,mat,cloth_weight,7,True)

    # Face casting: widths and projection follow jaw, bridge, brow, temples.
    profile=[(1.484,.025,-.141,-.090),(1.496,.044,-.162,-.084),
             (1.514,.058,-.171,-.077),(1.536,.068,-.163,-.073),
             (1.558,.079,-.154,-.071),(1.580,.090,-.147,-.073),
             (1.603,.098,-.147,-.076),(1.625,.102,-.146,-.079),
             (1.649,.102,-.144,-.079),(1.668,.096,-.140,-.083),
             (1.685,.083,-.137,-.089),(1.697,.067,-.129,-.092),
             (1.705,.046,-.123,-.095),(1.712,.017,-.119,-.103)]
    def face_pt(row,u):
        z,rx,cy,edge=profile[row]
        x=rx*u
        arch=abs(u)**1.68
        y=cy+(edge-cy)*arch
        # Midline ridge and paired valley soften into the bridge between the eyes.
        d=exp(-((z-1.574)/.060)**2)
        y-=.0073*exp(-(x/.015)**2)*d
        y+=.0038*exp(-((abs(x)-.026)/.009)**2)*d
        return Vector((x,y,z+.0017*cos(pi*u/2)*sin((z-1.48)*18)))
    nt=25
    face=[face_pt(j,-1+2*i/(nt-1)) for j in range(len(profile)) for i in range(nt)]
    fs=[]
    for j in range(len(profile)-1):
        for i in range(nt-1):
            a=j*nt+i
            fs.append((a,a+1,a+1+nt,a+nt))
    emit("Respirator_Moulded_Face",face,fs,"Mask","Head")
    # Dark rubber return flange is visible as a sliver just inside the textile welt.
    for side,suf in ((-1,"R"),(1,"L")):
        path=[face_pt(i,side*.974) for i in range(1,len(profile)-1)]
        pipe("Face_Seal_"+suf,path,.0060,"Rubber","Head",9)
        path=[face_pt(i,side*(.61-.038*(i-2))) for i in range(2,7)]
        pipe("Respirator_Cast_Cheek_Flute_"+suf,path,lambda t:.0010+.0013*sin(pi*t),"Mask","Head",6)
    def radial(name,centre,axis,profile,mat,skin,n=42,frontcap=False):
        centre=Vector(centre); axis=Vector(axis).normalized()
        u=Vector((0,0,1)).cross(axis)
        if u.length_squared<.1:
            u=Vector((1,0,0)).cross(axis)
        u.normalize()
        v=axis.cross(u).normalized()
        pts=[]
        for h,r in profile:
            pts.extend(centre+h*axis+r*(cos(tau*i/n)*u+sin(tau*i/n)*v) for i in range(n))
        fs=strips(n,len(profile))
        if frontcap:
            fs.append(tuple(range((len(profile)-1)*n,len(profile)*n)))
        emit(name,pts,fs,mat,skin)
        return centre,axis,u,v
    for side,suf in ((-1,"R"),(1,"L")):
        ctr=Vector((side*.0515,-.1331,1.6395))
        ax=Vector((side*.295,-.955,.031)).normalized()
        radial("Eyepiece_"+suf+"_BellowsSeal",ctr,ax, [(-.012,.038),(-.008,.0460),
              (-.004,.0476),(.001,.0465),(.0065,.0448)],"Rubber","Head")
        radial("Eyepiece_"+suf+"_PressedMetal",ctr,ax,[(.001,.0448),(.0035,.0460),
              (.007,.0460),(.010,.0439),(.0102,.0418),(.0078,.0406)],"Metal","Head")
        radial("Eyepiece_"+suf+"_BeadedEdge",ctr,ax,[(.007,.0423),(.0105,.0426),
              (.0115,.0410),(.0103,.0395)],"Mask","Head")
        radial("Eyepiece_"+suf+"_GlassSeal",ctr,ax,[(.0085,.0399),(.011,.0398),
              (.012,.0386),(.010,.0377)],"Lining","Head")
        c,a,u,v=radial("Eyepiece_"+suf+"_SmokedConvexLens",ctr,ax,
               [(.0095,.0387),(.0118,.0356),(.0138,.0280),(.0153,.0170),(.0158,.006)],
               "Lens","Head",48,True)
        # A thin crescent lives on the optical bevel; the broad lens stays smoked.
        rim=[c+a*.0118+.0394*(u*cos(t)+v*sin(t)) for t in
             [pi*(.55+.21*j/9) for j in range(10)]]
        pipe("Eyepiece_"+suf+"_RimCatch",rim,lambda t:.00035+.00034*sin(pi*t),"Stitch","Head",5)

    outlet=Vector((0,-.156,1.510))
    outlet_axis=Vector((0,-.666,-.746)).normalized()
    radial("Respirator_Mouth_SealingBoot",outlet,outlet_axis,
           [(-.014,.025),(-.008,.040),(-.001,.043),(.009,.040),(.012,.036)],"Rubber","Head")
    radial("Respirator_Mouth_ThreadedCollar",outlet,outlet_axis,
           [(.003,.042),(.005,.044),(.012,.044),(.015,.041),
            (.022,.038),(.024,.036),(.023,.027)],"Metal","Head",36)
    radial("Respirator_Mouth_Outfeed",outlet,outlet_axis,
           [(.019,.037),(.026,.037),(.030,.032),(.037,.030),
            (.041,.025),(.049,.022)],"Mask","Head",32)

    # Arc-length resampling keeps the pitch of the ribs constant through the bend.
    start=outlet+outlet_axis*.045
    control=[start, Vector((.001,-.201,1.451)),Vector((.008,-.213,1.416)),
             Vector((.018,-.217,1.380)),Vector((.037,-.211,1.345)),
             Vector((.068,-.201,1.321)),Vector((.101,-.183,1.315)),
             Vector((.131,-.171,1.322)),Vector((.151,-.156,1.321)),
             Vector((.160,-.126,1.300))]
    def catmull(i,t):
        p0,p1=control[max(0,i-1)],control[i]
        p2,p3=control[i+1],control[min(i+2,len(control)-1)]
        return .5*(2*p1+(-p0+p2)*t+(2*p0-5*p1+4*p2-p3)*t*t+
                   (-p0+3*p1-3*p2+p3)*t*t*t)
    raw=[catmull(i,k/18) for i in range(len(control)-1) for k in range(18)] + [control[-1]]
    dist=[0.]
    for i in range(1,len(raw)):dist.append(dist[-1]+(raw[i]-raw[i-1]).length)
    length=dist[-1]
    def hose_weights(t):
        head=1-ease(t/.56)
        chest=ease((t-.20)/.68)
        neck=max(0,1-head-chest)
        total=head+chest+neck
        return {"Head":head/total,"Neck":neck/total,"UpperChest":chest/total}
    # Lathed as one flexible wall, with a rounded ridge and recessed root.
    n=18
    ridges=round(length/.0134)
    segments=ridges*6
    body=[]; weights=[]; prev=Vector((1,0,0)); cursor=0
    for j in range(segments+1):
        t=j/segments;s=t*length
        while cursor<len(raw)-2 and dist[cursor+1]<s:cursor+=1
        d=(raw[cursor+1]-raw[cursor]).normalized()
        u=(prev-d*prev.dot(d)).normalized();v=d.cross(u).normalized();prev=u
        p=raw[cursor].lerp(raw[cursor+1],(s-dist[cursor])/(dist[cursor+1]-dist[cursor]))
        roundcrest=(.5-.5*cos(tau*ridges*t))**.59
        rad=.0162+.0048*roundcrest
        w=hose_weights(t)
        for k in range(n):
            a=tau*k/n
            body.append(p+rad*(u*cos(a)+v*sin(a)));weights.append(w)
    emit("Breathing_Hose_Flexible_Corrugated",body,strips(n,segments+1),"Rubber",weights)
    end=control[-1];axis=(control[-2]-end).normalized()
    radial("Hose_Chest_Base",end,axis,[(-.009,.032),(-.002,.032),(.003,.029),(.006,.025)],"Canvas","UpperChest",32)
    radial("Hose_Chest_Clamp",end,axis,[(.001,.026),(.003,.0265),(.010,.0255),(.013,.0218)],"Metal","UpperChest",32)
