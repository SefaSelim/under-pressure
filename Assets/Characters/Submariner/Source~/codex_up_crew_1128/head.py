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
        row=min(int(k),len(stages)-2)
        a=k-row
        width,height,zc,y=[(1-a)*p+a*q for p,q in zip(stages[row],stages[row+1])]
        s,c=sin(t),cos(t)
        face=max(0,1-k/6.)
        lower=max(0,-s)
        x=width*c*(1-.14*lower+.018*max(0,s))
        z=zc+height*s
        # Cut a peaked brow into the front hem. From profile the cloth visibly
        # overhangs the upper rims and then runs back to a flatter crown.
        brow=max(0,s)**1.80
        y-=face*(.061*brow + .024*lower**1.35)
        z-=.010*face*brow
        z+=.0045*exp(-((k-4.2)/1.9)**2)*brow
        z+=.003*sin(t*4+.30*k)*brow*ease(k/3)*(1-ease((k-7)/3))
        if s>.69:
            z+=.005*exp(-((abs(c)-.42)/.15)**2)*ease((k-.8)/3)*(1-ease((k-8)/3))
        side=abs(c)**.65
        asymmetric=.018*sin(t*2+.33*k)
        # Pressed triangular folds fan back from each temple. Every fold has a
        # rolled light-catching ridge and a narrower valley immediately below.
        ridges=[(.19-.060*k,-.001+.014*exp(-((k-4.4)/3.1)**2),.088),
                (-.21-.032*k,.015*exp(-((k-5.4)/3.2)**2),.071),
                (-.59+.012*k,.012*exp(-((k-6.1)/3.0)**2),.062),
                (-.82+.011*k,.0085*exp(-((k-7.1)/3.3)**2),.053)]
        fold=0
        for mid,amplitude,width_t in ridges:
            d=s-mid-asymmetric
            fold+=amplitude*(exp(-(d/width_t)**2)-.80*exp(-((d+.070)/(width_t*.67))**2))
        fold*=side*ease((k-.8)/2)
        x+=fold*c
        z+=fold*(s*.57-.12)
        y+=fold*max(0,k-4)*.13
        # The skirt bunches at the nape instead of tracking the jaw like a helmet.
        drape=ease((k-2)/2.7)*(1-ease((k-9.7)/2.2))
        z-=.013*exp(-((s+.71)/.31)**2)*drape*(.8+.2*sin(k))
        x+=.006*lower*c*drape
        return Vector((x,y,z))
    N=88
    section_count=(len(stages)-1)*3+1
    hood=[hoodpos(k/3,tau*i/N) for k in range(section_count) for i in range(N)]
    hood_faces=strips(N,section_count,True)
    hood_faces.append(tuple(reversed(range((section_count-1)*N,section_count*N))))
    emit("Hood_Tailored_Envelope",hood,hood_faces,"Suit",cloth_weight)
    for j,mat,r in ((0,"Rubber",.0045),(1,"Canvas",.0044),(2,"Seam",.00235),(2.57,"Stitch",.00085)):
        pipe("Hood_Aperture_Welt_%02d"%j,[hoodpos(j,tau*k/80) for k in range(80)],r,mat,cloth_weight,7,True)
    # Tailored inset around the mask. The dark sloping return is especially
    # visible at the temples and jaw where the hood stands clear of the face.
    gusset=[]
    for r in range(4):
        u=r/3
        for i in range(N):
            t=tau*i/N
            p=hoodpos(0,t)
            p.x*=1-u*.105
            p.y+=u*(.008+.005*abs(cos(t)))
            p.z-=u*.011*sin(t)
            gusset.append(p)
    emit("Hood_Shadow_Return_Around_Face",gusset,strips(N,4,True),"Lining",cloth_weight)
    # A welted fabric strip is let into either side of the crown. Both seams
    # keep their width across the back of the head and continue down the nape.
    def crown_track(side,target=.048):
        points=[]
        for vertical in (1,-1):
            samples=[1.6+i*.2 for i in range(48)]
            if vertical<0:samples=list(reversed([k for k in samples if k>=5.0]))
            for k in samples:
                row=int(k);a=k-row
                radius=stages[row][0]*(1-a)+stages[row+1][0]*a
                if radius<target:continue
                angle=vertical*math.acos(min(1,target/radius))
                theta=angle if side>0 else pi-angle
                p=hoodpos(k,theta)
                p+=Vector((side*.0009,.0012*ease((k-6)/3),vertical*.0009))
                points.append(p)
        return points
    for side,suf in ((-1,"R"),(1,"L")):
        pipe("Hood_Crown_Fell_"+suf,crown_track(side),.00345,"Seam",cloth_weight,9)
        pipe("Hood_Crown_Inseam_"+suf,crown_track(side,.0448),.00155,"Suit",cloth_weight,6)
        pipe("Hood_Crown_Topstitch_"+suf,crown_track(side,.0497),.00095,"Stitch",cloth_weight,6)
    # Deep front brim formed from folded fabric, with a darker underside.
    brows=[]
    for j in range(5):
        v=j/4
        for i in range(47):
            u=i/46
            t=.04*pi+.92*pi*u
            p=hoodpos(1.1+2.7*v,t)
            p.y-=(.0025+.011*(1-v))*sin(pi*u)**.55
            p.z+=.0025*sin(pi*v)*sin(pi*u)
            brows.append(p)
    fs=[(j*47+i,j*47+i+1,(j+1)*47+i+1,(j+1)*47+i) for j in range(4) for i in range(46)]
    emit("Hood_Sewn_Projecting_Brow",brows,[f[::-1] for f in fs],"Suit",cloth_weight)
    pipe("Hood_Brim_Folded_Lip",brows[:47],lambda t:.0016+.0020*sin(pi*t),"Seam",cloth_weight,8)
    # Rear joining seam sits on the back dome down to the accordion at the nape.
    back=[hoodpos(k,pi*.5) for k in (9,10,11,12)]+[hoodpos(k,-pi*.5) for k in (12,11,10,9,8,7,6)]
    pipe("Hood_CentreBack_Joining",back,.00185,"Seam",cloth_weight)

    # The neck gusset tucks underneath the hood and joins the shoulders.
    collar_layers=[(1.420,.127,.111), (1.432,.125,.109),(1.448,.118,.103),
                   (1.462,.111,.096),(1.477,.113,.101),(1.492,.114,.102),
                   (1.508,.106,.095),(1.525,.090,.084)]
    def collarpos(layer,a):
        z,rx,ry=collar_layers[layer]
        ripple=(.004*sin(3*a+layer*.47)+.003*sin(5*a-layer*.36))
        pleat=exp(-((layer-3.3-.92*sin(2*a+.6))/.76)**2)*(.011+.004*cos(3*a))
        ripple+=pleat
        return Vector(((rx+ripple)*cos(a),-.001+(ry+ripple)*sin(a),
                       z+.010*sin(a)+.005*sin(2*a+.75)+.004*cos(3*a+layer*.4)))
    nc=48
    collar=[collarpos(k,tau*i/nc) for k in range(len(collar_layers)) for i in range(nc)]
    emit("Hood_Folded_Neck_Gusset",collar,strips(nc,len(collar_layers)),"Suit",cloth_weight)
    for k,mat,r in ((0,"Seam",.0029),(1,"Suit",.00165)):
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
        j=min(int(row),len(profile)-2)
        t=row-j
        z,rx,cy,edge=[a*(1-t)+b*t for a,b in zip(profile[j],profile[j+1])]
        x=rx*u
        arch=abs(u)**1.9
        y=cy+(edge-cy)*arch
        # A deep bridge runs between the lenses and feeds into the snout. The
        # tapering flutes follow a broad cheekbone, then pinch into the coupler.
        center_d=exp(-((z-1.592)/.070)**4)
        ridge_width=.010+.005*exp(-((z-1.553)/.035)**2)
        y-=.021*exp(-(x/ridge_width)**2)*center_d
        cheek=exp(-((z-1.563)/.052)**4)
        flute_x=.021+(.030*ease((z-1.524)/.084))
        y+=.011*exp(-((abs(x)-flute_x)/.009)**2)*cheek
        y-=.008*exp(-((abs(x)-flute_x-.014)/.009)**2)*cheek
        y-=.010*exp(-((z-1.524)/.030)**2)*exp(-(x/.043)**4)
        y+=.0105*exp(-((abs(x)-.051)/.032)**2-((z-1.640)/.030)**2)
        return Vector((x,y,z+.0017*cos(pi*u/2)*sin((z-1.48)*18)))
    def face_at(x,z):
        j=0
        while j<len(profile)-2 and profile[j+1][0]<z:j+=1
        t=min(1,max(0,(z-profile[j][0])/(profile[j+1][0]-profile[j][0])))
        width=profile[j][1]*(1-t)+profile[j+1][1]*t
        return face_pt(j+t,max(-1,min(1,x/width)))
    nt=45
    nr=(len(profile)-1)*3+1
    face=[face_pt(j/3,-1+2*i/(nt-1)) for j in range(nr) for i in range(nt)]
    fs=[]
    for j in range(nr-1):
        for i in range(nt-1):
            a=j*nt+i
            fs.append((a,a+1,a+1+nt,a+nt))
    emit("Respirator_Moulded_Face",face,fs,"Mask","Head")
    # Dark rubber return flange is visible as a sliver just inside the textile welt.
    for side,suf in ((-1,"R"),(1,"L")):
        path=[face_pt(i/3,side*.977) for i in range(2,nr-3)]
        pipe("Face_Seal_"+suf,path,.0090,"Rubber","Head",10)
    def radial(name,centre,axis,profile,mat,skin,n=42,frontcap=False):
        centre=Vector(centre); axis=Vector(axis).normalized()
        u=Vector((0,0,1)).cross(axis)
        if u.length_squared<.1:
            u=Vector((1,0,0)).cross(axis)
        u.normalize()
        v=axis.cross(u).normalized()
        pts=[]
        for h,r in profile:
            pts.extend(centre+h*axis+(r*.915 if name.startswith("Eyepiece") else r)*(cos(tau*i/n)*u+sin(tau*i/n)*v) for i in range(n))
        fs=strips(n,len(profile))
        if frontcap:
            fs.append(tuple(range((len(profile)-1)*n,len(profile)*n)))
        emit(name,pts,fs,mat,skin)
        return centre,axis,u,v
    for side,suf in ((-1,"R"),(1,"L")):
        ctr=Vector((side*.0540,-.1375,1.6396))
        ax=Vector((side*.315,-.948,.043)).normalized()
        optic_u=Vector((0,0,1)).cross(ax).normalized()
        optic_v=ax.cross(optic_u).normalized()
        # A broad, asymmetric orbital casting routes the upper lip into the
        # brow and the lower lip into the cheek. The metal cell sits inside it.
        nrim=56
        orbital=[]
        for layer in range(5):
            q=layer/4
            for i in range(nrim):
                t=tau*i/nrim
                cs,sn=cos(t),sin(t)
                d=optic_u*cs+optic_v*sn
                outer=.057+.006*max(0,sn)-.002*max(0,-side*cs)
                edge=ctr+d*outer
                edge=face_at(edge.x,edge.z)
                lip=ctr+d*.0405-ax*.001
                p=edge.lerp(lip,q)
                p+=ax*(.0045+.006*max(0,sn)+.002*max(0,side*cs))*sin(pi*q)
                orbital.append(p)
        emit("Respirator_Sculpted_OrbitalCup_"+suf,orbital,strips(nrim,5),"Mask","Head")
        radial("Eyepiece_"+suf+"_BellowsSeal",ctr,ax, [(-.012,.038),(-.008,.0460),
              (-.004,.0476),(.001,.0465),(.0065,.0448)],"Rubber","Head")
        radial("Eyepiece_"+suf+"_PressedMetal",ctr,ax,[(.001,.0448),(.0035,.0460),
              (.007,.0460),(.010,.0439),(.0102,.0418),(.0078,.0406)],"Metal","Head")
        radial("Eyepiece_"+suf+"_BeadedEdge",ctr,ax,[(.007,.0423),(.0105,.0426),
              (.0115,.0410),(.0103,.0395)],"Mask","Head")
        radial("Eyepiece_"+suf+"_GlassSeal",ctr,ax,[(.0085,.0399),(.011,.0398),
              (.012,.0386),(.010,.0377)],"Lining","Head")
        c,a,u,v=radial("Eyepiece_"+suf+"_SmokedConvexLens",ctr,ax,
               [(.0091,.0387),(.0099,.0356),(.0103,.0280),(.0106,.0170),(.0107,.006)],
               "Lens","Head",48,True)
        # A thin crescent lives on the optical bevel; the broad lens stays smoked.
        rim=[c+a*.0108+.0363*(u*cos(t)+v*sin(t)) for t in
             [pi*(.55+.21*j/9) for j in range(10)]]
        pipe("Eyepiece_"+suf+"_RimCatch",rim,lambda t:.00035+.00034*sin(pi*t),"Stitch","Head",5)

    outlet=Vector((0,-.168,1.511))
    outlet_axis=Vector((0,-.626,-.780)).normalized()
    radial("Respirator_Mouth_SealingBoot",outlet,outlet_axis,
           [(-.014,.025),(-.008,.040),(-.001,.043),(.009,.040),(.012,.036)],"Rubber","Head")
    mc,ma,mu,mv=radial("Respirator_Mouth_SegmentedLock",outlet,outlet_axis,
           [(.002,.042),(.004,.0445),(.013,.0445),(.015,.0415),
            (.019,.040),(.021,.037),(.021,.027)],"Metal","Head",30)
    # Recessed grooves in the shoulders of the locking ring are visible in profile.
    for k in range(10):
        a=tau*(k+.5)/10
        p=mc+.0442*(mu*cos(a)+mv*sin(a))
        pipe("Mouth_Lock_Keyway_%02d"%k,[p+ma*.004,p+ma*.011],
             .0017,"Rubber","Head",6)
    radial("Respirator_Mouth_BlackGasket",outlet,outlet_axis,
           [(.017,.038),(.019,.0405),(.024,.0405),(.026,.0355)],"Rubber","Head",32)
    radial("Respirator_Mouth_MilledNeck",outlet,outlet_axis,
           [(.024,.036),(.027,.037),(.031,.035),(.035,.0295),(.039,.0295)],"Metal","Head",24)
    radial("Respirator_Mouth_FlexibleCuff",outlet,outlet_axis,
           [(.035,.0292),(.040,.0305),(.043,.030),(.049,.024),(.052,.023)],"Rubber","Head",32)

    # Arc-length resampling keeps the pitch of the ribs constant through the bend.
    start=outlet+outlet_axis*.050
    control=[start, Vector((.001,-.213,1.447)),Vector((.008,-.224,1.411)),
             Vector((.018,-.226,1.375)),Vector((.037,-.219,1.339)),
             Vector((.068,-.205,1.313)),Vector((.101,-.185,1.308)),
             Vector((.131,-.171,1.319)),Vector((.151,-.156,1.321)),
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
    n=22
    ridges=round(length/.0165)
    segments=ridges*8
    body=[]; weights=[]; prev=Vector((1,0,0)); cursor=0
    for j in range(segments+1):
        t=j/segments;s=t*length
        while cursor<len(raw)-2 and dist[cursor+1]<s:cursor+=1
        d=(raw[cursor+1]-raw[cursor]).normalized()
        u=(prev-d*prev.dot(d)).normalized();v=d.cross(u).normalized();prev=u
        p=raw[cursor].lerp(raw[cursor+1],(s-dist[cursor])/(dist[cursor+1]-dist[cursor]))
        roundcrest=(.5-.5*cos(tau*ridges*t))**.58
        outer=.0020*(1-t)+.0014*sin(pi*t)
        rad=.0166+outer+.0066*roundcrest
        w=hose_weights(t)
        for k in range(n):
            a=tau*k/n
            body.append(p+rad*(u*cos(a)+v*sin(a)));weights.append(w)
    emit("Breathing_Hose_Flexible_Corrugated",body,strips(n,segments+1),"Rubber",weights)
    end=control[-1];axis=(control[-2]-end).normalized()
    radial("Hose_Chest_Base",end,axis,[(-.009,.032),(-.002,.032),(.003,.029),(.006,.025)],"Canvas","UpperChest",32)
    radial("Hose_Chest_Clamp",end,axis,[(.001,.026),(.003,.0265),(.010,.0255),(.013,.0218)],"Metal","UpperChest",32)
